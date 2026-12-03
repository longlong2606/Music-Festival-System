using System;
using MySqlConnector;

namespace FestivalOperations.DataAccess
{
    /// <summary>
    /// Factory class providing centralized database connection management.
    /// Supports flexible connection strings for MySQL / MariaDB (e.g. XAMPP, Laragon, MySQL Server).
    /// </summary>
    public static class DbConnectionFactory
    {
        /// <summary>
        /// Default connection string for local MySQL database.
        /// Can be configured for standard root without password or custom credentials.
        /// </summary>
        public static string ConnectionString { get; set; } = 
            "Server=localhost;Port=3306;Database=FestivalDB;User ID=root;Password=123456789;AllowUserVariables=True;";

        /// <summary>
        /// Creates and returns a new open MySqlConnection.
        /// </summary>
        public static MySqlConnection CreateConnection()
        {
            var connection = new MySqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        /// <summary>
        /// Tests whether the database connection can be opened successfully.
        /// </summary>
        public static bool TestConnection(out string errorMessage)
        {
            try
            {
                using var conn = new MySqlConnection(ConnectionString);
                conn.Open();
                errorMessage = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}
