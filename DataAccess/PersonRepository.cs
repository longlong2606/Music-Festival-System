using System;
using System.Collections.Generic;
using MySqlConnector;
using FestivalOperations.Models;

namespace FestivalOperations.DataAccess
{
    /// <summary>
    /// Data Access Layer (DAL) implementation for Person entities and derived roles.
    /// In accordance with architecture requirements:
    /// - Contains all raw SQL/MySQL commands.
    /// - Uses parameterized queries to prevent SQL Injection attacks.
    /// - Uses Database Transactions to guarantee ACID properties during multi-table insertions/updates.
    /// </summary>
    public class PersonRepository : IPersonRepository
    {
        // ---------------------------------------------------------
        // Read Operations
        // ---------------------------------------------------------

        /// <summary>
        /// Retrieves all persons from the database, hydrating concrete derived instances (Performer, Crew, Vendor).
        /// Demonstrates Polymorphic collection loading.
        /// </summary>
        public List<Person> GetAll()
        {
            var results = new List<Person>();
            using var conn = DbConnectionFactory.CreateConnection();

            const string sql = "SELECT PersonID, Name, Telephone, Email, Role FROM Persons ORDER BY PersonID ASC;";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            var basicList = new List<(int id, string name, string tel, string email, string role)>();
            while (reader.Read())
            {
                basicList.Add((
                    reader.GetInt32("PersonID"),
                    reader.GetString("Name"),
                    reader.GetString("Telephone"),
                    reader.GetString("Email"),
                    reader.GetString("Role")
                ));
            }
            reader.Close();

            // Populate specific subclass details for each record
            foreach (var item in basicList)
            {
                var fullPerson = LoadPersonDetails(conn, item.id, item.name, item.tel, item.email, item.role);
                if (fullPerson != null)
                {
                    results.Add(fullPerson);
                }
            }

            return results;
        }

        /// <summary>
        /// Retrieves a single Person by their unique ID.
        /// </summary>
        public Person? GetById(int personId)
        {
            using var conn = DbConnectionFactory.CreateConnection();
            const string sql = "SELECT PersonID, Name, Telephone, Email, Role FROM Persons WHERE PersonID = @PersonID;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@PersonID", personId);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return null;

            int id = reader.GetInt32("PersonID");
            string name = reader.GetString("Name");
            string tel = reader.GetString("Telephone");
            string email = reader.GetString("Email");
            string role = reader.GetString("Role");
            reader.Close();

            return LoadPersonDetails(conn, id, name, tel, email, role);
        }

        /// <summary>
        /// Retrieves a Person by email address. Used for checking duplicate emails before adding/updating.
        /// </summary>
        public Person? GetByEmail(string email)
        {
            using var conn = DbConnectionFactory.CreateConnection();
            const string sql = "SELECT PersonID, Name, Telephone, Email, Role FROM Persons WHERE LOWER(Email) = LOWER(@Email);";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Email", email.Trim());

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return null;

            int id = reader.GetInt32("PersonID");
            string name = reader.GetString("Name");
            string tel = reader.GetString("Telephone");
            string foundEmail = reader.GetString("Email");
            string role = reader.GetString("Role");
            reader.Close();

            return LoadPersonDetails(conn, id, name, tel, foundEmail, role);
        }

        /// <summary>
        /// Retrieves all persons belonging to a specific role.
        /// </summary>
        public List<Person> GetByRole(string role)
        {
            var results = new List<Person>();
            using var conn = DbConnectionFactory.CreateConnection();

            const string sql = "SELECT PersonID, Name, Telephone, Email, Role FROM Persons WHERE LOWER(Role) = LOWER(@Role) ORDER BY PersonID ASC;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Role", role.Trim());

            using var reader = cmd.ExecuteReader();
            var basicList = new List<(int id, string name, string tel, string email, string role)>();
            while (reader.Read())
            {
                basicList.Add((
                    reader.GetInt32("PersonID"),
                    reader.GetString("Name"),
                    reader.GetString("Telephone"),
                    reader.GetString("Email"),
                    reader.GetString("Role")
                ));
            }
            reader.Close();

            foreach (var item in basicList)
            {
                var fullPerson = LoadPersonDetails(conn, item.id, item.name, item.tel, item.email, item.role);
                if (fullPerson != null)
                {
                    results.Add(fullPerson);
                }
            }

            return results;
        }

        // ---------------------------------------------------------
        // Create (Insert) Operations with Transactions
        // ---------------------------------------------------------

        /// <summary>
        /// Adds a new Performer, saving common person info, fee, and link table records (PerformerGenres).
        /// </summary>
        public int AddPerformer(Performer performer)
        {
            using var conn = DbConnectionFactory.CreateConnection();
            using var trans = conn.BeginTransaction();
            try
            {
                // 1. Insert into Persons
                int personId = InsertBasePerson(conn, trans, performer);

                // 2. Insert into Performers
                const string sqlPerf = "INSERT INTO Performers (PersonID, Fee) VALUES (@PersonID, @Fee);";
                using (var cmdPerf = new MySqlCommand(sqlPerf, conn, trans))
                {
                    cmdPerf.Parameters.AddWithValue("@PersonID", personId);
                    cmdPerf.Parameters.AddWithValue("@Fee", performer.Fee);
                    cmdPerf.ExecuteNonQuery();
                }

                // 3. Insert Genres via Link Table
                SavePerformerGenres(conn, trans, personId, performer.Genres);

                trans.Commit();
                performer.PersonID = personId;
                return personId;
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Adds a new Crew member into Persons and Crew tables.
        /// </summary>
        public int AddCrew(Crew crew)
        {
            using var conn = DbConnectionFactory.CreateConnection();
            using var trans = conn.BeginTransaction();
            try
            {
                int personId = InsertBasePerson(conn, trans, crew);

                const string sqlCrew = "INSERT INTO Crew (PersonID, HourlyRate, EmploymentType, WeeklyHours) " +
                                       "VALUES (@PersonID, @HourlyRate, @EmploymentType, @WeeklyHours);";
                using (var cmd = new MySqlCommand(sqlCrew, conn, trans))
                {
                    cmd.Parameters.AddWithValue("@PersonID", personId);
                    cmd.Parameters.AddWithValue("@HourlyRate", crew.HourlyRate);
                    cmd.Parameters.AddWithValue("@EmploymentType", crew.EmploymentType);
                    cmd.Parameters.AddWithValue("@WeeklyHours", crew.WeeklyHours);
                    cmd.ExecuteNonQuery();
                }

                trans.Commit();
                crew.PersonID = personId;
                return personId;
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Adds a new Vendor into Persons, Vendors, and VendorCategories link table.
        /// </summary>
        public int AddVendor(Vendor vendor)
        {
            using var conn = DbConnectionFactory.CreateConnection();
            using var trans = conn.BeginTransaction();
            try
            {
                int personId = InsertBasePerson(conn, trans, vendor);

                const string sqlVendor = "INSERT INTO Vendors (PersonID, StallName) VALUES (@PersonID, @StallName);";
                using (var cmd = new MySqlCommand(sqlVendor, conn, trans))
                {
                    cmd.Parameters.AddWithValue("@PersonID", personId);
                    cmd.Parameters.AddWithValue("@StallName", vendor.StallName);
                    cmd.ExecuteNonQuery();
                }

                SaveVendorCategories(conn, trans, personId, vendor.Categories);

                trans.Commit();
                vendor.PersonID = personId;
                return personId;
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        // ---------------------------------------------------------
        // Update Operations
        // ---------------------------------------------------------

        /// <summary>
        /// Updates an existing Performer, fee, and genres.
        /// </summary>
        public bool UpdatePerformer(Performer performer)
        {
            using var conn = DbConnectionFactory.CreateConnection();
            using var trans = conn.BeginTransaction();
            try
            {
                UpdateBasePerson(conn, trans, performer);

                const string sql = "UPDATE Performers SET Fee = @Fee WHERE PersonID = @PersonID;";
                using (var cmd = new MySqlCommand(sql, conn, trans))
                {
                    cmd.Parameters.AddWithValue("@Fee", performer.Fee);
                    cmd.Parameters.AddWithValue("@PersonID", performer.PersonID);
                    cmd.ExecuteNonQuery();
                }

                // Delete old genres and insert updated ones
                const string sqlDel = "DELETE FROM PerformerGenres WHERE PersonID = @PersonID;";
                using (var cmdDel = new MySqlCommand(sqlDel, conn, trans))
                {
                    cmdDel.Parameters.AddWithValue("@PersonID", performer.PersonID);
                    cmdDel.ExecuteNonQuery();
                }
                SavePerformerGenres(conn, trans, performer.PersonID, performer.Genres);

                trans.Commit();
                return true;
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Updates an existing Crew member.
        /// </summary>
        public bool UpdateCrew(Crew crew)
        {
            using var conn = DbConnectionFactory.CreateConnection();
            using var trans = conn.BeginTransaction();
            try
            {
                UpdateBasePerson(conn, trans, crew);

                const string sql = "UPDATE Crew SET HourlyRate = @HourlyRate, EmploymentType = @EmploymentType, WeeklyHours = @WeeklyHours WHERE PersonID = @PersonID;";
                using (var cmd = new MySqlCommand(sql, conn, trans))
                {
                    cmd.Parameters.AddWithValue("@HourlyRate", crew.HourlyRate);
                    cmd.Parameters.AddWithValue("@EmploymentType", crew.EmploymentType);
                    cmd.Parameters.AddWithValue("@WeeklyHours", crew.WeeklyHours);
                    cmd.Parameters.AddWithValue("@PersonID", crew.PersonID);
                    cmd.ExecuteNonQuery();
                }

                trans.Commit();
                return true;
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Updates an existing Vendor and their product categories.
        /// </summary>
        public bool UpdateVendor(Vendor vendor)
        {
            using var conn = DbConnectionFactory.CreateConnection();
            using var trans = conn.BeginTransaction();
            try
            {
                UpdateBasePerson(conn, trans, vendor);

                const string sql = "UPDATE Vendors SET StallName = @StallName WHERE PersonID = @PersonID;";
                using (var cmd = new MySqlCommand(sql, conn, trans))
                {
                    cmd.Parameters.AddWithValue("@StallName", vendor.StallName);
                    cmd.Parameters.AddWithValue("@PersonID", vendor.PersonID);
                    cmd.ExecuteNonQuery();
                }

                // Refresh categories
                const string sqlDel = "DELETE FROM VendorCategories WHERE PersonID = @PersonID;";
                using (var cmdDel = new MySqlCommand(sqlDel, conn, trans))
                {
                    cmdDel.Parameters.AddWithValue("@PersonID", vendor.PersonID);
                    cmdDel.ExecuteNonQuery();
                }
                SaveVendorCategories(conn, trans, vendor.PersonID, vendor.Categories);

                trans.Commit();
                return true;
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        // ---------------------------------------------------------
        // Delete Operation
        // ---------------------------------------------------------

        /// <summary>
        /// Deletes a person by ID. Cascades automatically to child and link tables.
        /// </summary>
        public bool Delete(int personId)
        {
            using var conn = DbConnectionFactory.CreateConnection();
            const string sql = "DELETE FROM Persons WHERE PersonID = @PersonID;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@PersonID", personId);
            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        // ---------------------------------------------------------
        // Extension Operations: Search & Masters
        // ---------------------------------------------------------

        /// <summary>
        /// Partial search by Name or Email (Extension Feature).
        /// </summary>
        public List<Person> SearchByNameOrEmail(string term)
        {
            var results = new List<Person>();
            using var conn = DbConnectionFactory.CreateConnection();

            const string sql = "SELECT PersonID, Name, Telephone, Email, Role FROM Persons " +
                               "WHERE Name LIKE @Term OR Email LIKE @Term ORDER BY PersonID ASC;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Term", $"%{term.Trim()}%");

            using var reader = cmd.ExecuteReader();
            var basicList = new List<(int id, string name, string tel, string email, string role)>();
            while (reader.Read())
            {
                basicList.Add((
                    reader.GetInt32("PersonID"),
                    reader.GetString("Name"),
                    reader.GetString("Telephone"),
                    reader.GetString("Email"),
                    reader.GetString("Role")
                ));
            }
            reader.Close();

            foreach (var item in basicList)
            {
                var fullPerson = LoadPersonDetails(conn, item.id, item.name, item.tel, item.email, item.role);
                if (fullPerson != null)
                {
                    results.Add(fullPerson);
                }
            }

            return results;
        }

        /// <summary>
        /// Retrieves all registered genres in master table.
        /// </summary>
        public List<string> GetAllMasterGenres()
        {
            var list = new List<string>();
            using var conn = DbConnectionFactory.CreateConnection();
            const string sql = "SELECT GenreName FROM Genres ORDER BY GenreName ASC;";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(reader.GetString("GenreName"));
            }
            return list;
        }

        /// <summary>
        /// Retrieves all registered categories in master table.
        /// </summary>
        public List<string> GetAllMasterCategories()
        {
            var list = new List<string>();
            using var conn = DbConnectionFactory.CreateConnection();
            const string sql = "SELECT CategoryName FROM Categories ORDER BY CategoryName ASC;";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(reader.GetString("CategoryName"));
            }
            return list;
        }

        // ---------------------------------------------------------
        // Private Internal Helpers
        // ---------------------------------------------------------

        private static int InsertBasePerson(MySqlConnection conn, MySqlTransaction trans, Person person)
        {
            const string sql = "INSERT INTO Persons (Name, Telephone, Email, Role) " +
                               "VALUES (@Name, @Telephone, @Email, @Role); SELECT LAST_INSERT_ID();";
            using var cmd = new MySqlCommand(sql, conn, trans);
            cmd.Parameters.AddWithValue("@Name", person.Name);
            cmd.Parameters.AddWithValue("@Telephone", person.Telephone);
            cmd.Parameters.AddWithValue("@Email", person.Email);
            cmd.Parameters.AddWithValue("@Role", person.Role);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private static void UpdateBasePerson(MySqlConnection conn, MySqlTransaction trans, Person person)
        {
            const string sql = "UPDATE Persons SET Name = @Name, Telephone = @Telephone, Email = @Email WHERE PersonID = @PersonID;";
            using var cmd = new MySqlCommand(sql, conn, trans);
            cmd.Parameters.AddWithValue("@Name", person.Name);
            cmd.Parameters.AddWithValue("@Telephone", person.Telephone);
            cmd.Parameters.AddWithValue("@Email", person.Email);
            cmd.Parameters.AddWithValue("@PersonID", person.PersonID);
            cmd.ExecuteNonQuery();
        }

        private static Person? LoadPersonDetails(MySqlConnection conn, int id, string name, string tel, string email, string role)
        {
            if (role.Equals("Performer", StringComparison.OrdinalIgnoreCase))
            {
                decimal fee = 0;
                const string sqlPerf = "SELECT Fee FROM Performers WHERE PersonID = @PersonID;";
                using (var cmd = new MySqlCommand(sqlPerf, conn))
                {
                    cmd.Parameters.AddWithValue("@PersonID", id);
                    var result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        fee = Convert.ToDecimal(result);
                }

                var genres = new List<string>();
                const string sqlG = "SELECT g.GenreName FROM Genres g " +
                                    "INNER JOIN PerformerGenres pg ON g.GenreID = pg.GenreID " +
                                    "WHERE pg.PersonID = @PersonID ORDER BY g.GenreName ASC;";
                using (var cmdG = new MySqlCommand(sqlG, conn))
                {
                    cmdG.Parameters.AddWithValue("@PersonID", id);
                    using var reader = cmdG.ExecuteReader();
                    while (reader.Read())
                    {
                        genres.Add(reader.GetString("GenreName"));
                    }
                }

                return new Performer(id, name, tel, email, fee, genres);
            }
            else if (role.Equals("Crew", StringComparison.OrdinalIgnoreCase))
            {
                decimal rate = 0;
                string empType = "FullTime";
                int hours = 25;

                const string sqlCrew = "SELECT HourlyRate, EmploymentType, WeeklyHours FROM Crew WHERE PersonID = @PersonID;";
                using (var cmd = new MySqlCommand(sqlCrew, conn))
                {
                    cmd.Parameters.AddWithValue("@PersonID", id);
                    using var reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        rate = reader.GetDecimal("HourlyRate");
                        empType = reader.GetString("EmploymentType");
                        hours = reader.GetInt32("WeeklyHours");
                    }
                }

                return new Crew(id, name, tel, email, rate, empType, hours);
            }
            else if (role.Equals("Vendor", StringComparison.OrdinalIgnoreCase))
            {
                string stall = string.Empty;
                const string sqlV = "SELECT StallName FROM Vendors WHERE PersonID = @PersonID;";
                using (var cmd = new MySqlCommand(sqlV, conn))
                {
                    cmd.Parameters.AddWithValue("@PersonID", id);
                    var result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        stall = result.ToString() ?? "";
                }

                var cats = new List<string>();
                const string sqlCat = "SELECT c.CategoryName FROM Categories c " +
                                      "INNER JOIN VendorCategories vc ON c.CategoryID = vc.CategoryID " +
                                      "WHERE vc.PersonID = @PersonID ORDER BY c.CategoryName ASC;";
                using (var cmdC = new MySqlCommand(sqlCat, conn))
                {
                    cmdC.Parameters.AddWithValue("@PersonID", id);
                    using var reader = cmdC.ExecuteReader();
                    while (reader.Read())
                    {
                        cats.Add(reader.GetString("CategoryName"));
                    }
                }

                return new Vendor(id, name, tel, email, stall, cats);
            }

            return null;
        }

        private static void SavePerformerGenres(MySqlConnection conn, MySqlTransaction trans, int personId, List<string> genres)
        {
            foreach (var genreName in genres)
            {
                if (string.IsNullOrWhiteSpace(genreName)) continue;
                
                // Get or insert genre in master table
                int genreId = GetOrInsertGenre(conn, trans, genreName.Trim());

                // Insert into link table
                const string sqlLink = "INSERT IGNORE INTO PerformerGenres (PersonID, GenreID) VALUES (@PersonID, @GenreID);";
                using var cmdLink = new MySqlCommand(sqlLink, conn, trans);
                cmdLink.Parameters.AddWithValue("@PersonID", personId);
                cmdLink.Parameters.AddWithValue("@GenreID", genreId);
                cmdLink.ExecuteNonQuery();
            }
        }

        private static void SaveVendorCategories(MySqlConnection conn, MySqlTransaction trans, int personId, List<string> categories)
        {
            foreach (var catName in categories)
            {
                if (string.IsNullOrWhiteSpace(catName)) continue;

                int catId = GetOrInsertCategory(conn, trans, catName.Trim());

                const string sqlLink = "INSERT IGNORE INTO VendorCategories (PersonID, CategoryID) VALUES (@PersonID, @CategoryID);";
                using var cmdLink = new MySqlCommand(sqlLink, conn, trans);
                cmdLink.Parameters.AddWithValue("@PersonID", personId);
                cmdLink.Parameters.AddWithValue("@CategoryID", catId);
                cmdLink.ExecuteNonQuery();
            }
        }

        private static int GetOrInsertGenre(MySqlConnection conn, MySqlTransaction trans, string genreName)
        {
            const string sqlSelect = "SELECT GenreID FROM Genres WHERE LOWER(GenreName) = LOWER(@GenreName);";
            using (var cmd = new MySqlCommand(sqlSelect, conn, trans))
            {
                cmd.Parameters.AddWithValue("@GenreName", genreName);
                var id = cmd.ExecuteScalar();
                if (id != null && id != DBNull.Value)
                    return Convert.ToInt32(id);
            }

            const string sqlInsert = "INSERT INTO Genres (GenreName) VALUES (@GenreName); SELECT LAST_INSERT_ID();";
            using (var cmdIns = new MySqlCommand(sqlInsert, conn, trans))
            {
                cmdIns.Parameters.AddWithValue("@GenreName", genreName);
                return Convert.ToInt32(cmdIns.ExecuteScalar());
            }
        }

        private static int GetOrInsertCategory(MySqlConnection conn, MySqlTransaction trans, string categoryName)
        {
            const string sqlSelect = "SELECT CategoryID FROM Categories WHERE LOWER(CategoryName) = LOWER(@CategoryName);";
            using (var cmd = new MySqlCommand(sqlSelect, conn, trans))
            {
                cmd.Parameters.AddWithValue("@CategoryName", categoryName);
                var id = cmd.ExecuteScalar();
                if (id != null && id != DBNull.Value)
                    return Convert.ToInt32(id);
            }

            const string sqlInsert = "INSERT INTO Categories (CategoryName) VALUES (@CategoryName); SELECT LAST_INSERT_ID();";
            using (var cmdIns = new MySqlCommand(sqlInsert, conn, trans))
            {
                cmdIns.Parameters.AddWithValue("@CategoryName", categoryName);
                return Convert.ToInt32(cmdIns.ExecuteScalar());
            }
        }
    }
}
