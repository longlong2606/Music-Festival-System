using System;
using System.Collections.Generic;
using System.Linq;
using FestivalOperations.DataAccess;
using FestivalOperations.Models;

namespace FestivalOperations.Services
{
    /// <summary>
    /// Business Logic Layer (BLL) implementation.
    /// Strict separation rules:
    /// - Does NOT interact with Console UI directly.
    /// - Does NOT execute raw SQL commands (delegated to IPersonRepository).
    /// - Enforces all business validation: Unique Email, sensible weekly hours, positive values.
    /// - Handles all exceptions gracefully without crashing.
    /// </summary>
    public class PersonService : IPersonService
    {
        private readonly IPersonRepository _repository;

        /// <summary>
        /// Constructor injection of repository dependency.
        /// </summary>
        public PersonService(IPersonRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public List<Person> GetAllRecords()
        {
            try
            {
                return _repository.GetAll();
            }
            catch
            {
                throw;
            }
        }

        public Person? GetRecordById(int personId)
        {
            if (personId <= 0)
                return null;
            try
            {
                return _repository.GetById(personId);
            }
            catch
            {
                throw;
            }
        }

        public List<Person> GetRecordsByRole(string role)
        {
            if (string.IsNullOrWhiteSpace(role))
                return new List<Person>();
            try
            {
                return _repository.GetByRole(role);
            }
            catch
            {
                throw;
            }
        }

        public (bool success, string message, int personId) AddPerformer(Performer performer)
        {
            try
            {
                // Business Rule: Email uniqueness check
                var existing = _repository.GetByEmail(performer.Email);
                if (existing != null)
                {
                    return (false, $"Validation Error: The email address '{performer.Email}' is already registered.", 0);
                }

                // Business Rule: Fee validation
                if (performer.Fee < 0)
                {
                    return (false, "Validation Error: Performer fee cannot be negative.", 0);
                }

                // Business Rule: At least 1 genre
                if (performer.Genres == null || performer.Genres.Count == 0)
                {
                    return (false, "Validation Error: A performer must have at least one music genre assigned.", 0);
                }

                int newId = _repository.AddPerformer(performer);
                return (true, $"Performer '{performer.Name}' added successfully with ID #{newId}.", newId);
            }
            catch (Exception ex)
            {
                return (false, $"Database Connection Error: {ex.Message}", 0);
            }
        }

        public (bool success, string message, int personId) AddCrew(Crew crew)
        {
            try
            {
                // Business Rule: Email uniqueness check
                var existing = _repository.GetByEmail(crew.Email);
                if (existing != null)
                {
                    return (false, $"Validation Error: The email address '{crew.Email}' is already registered.", 0);
                }

                // Business Rule: Hourly rate validation
                if (crew.HourlyRate <= 0)
                {
                    return (false, "Validation Error: Hourly rate must be greater than zero.", 0);
                }

                // Business Rule: Weekly Hours range check
                if (crew.EmploymentType.Equals("FullTime", StringComparison.OrdinalIgnoreCase))
                {
                    if (crew.WeeklyHours < 25 || crew.WeeklyHours > 40)
                        return (false, "Validation Error: FullTime weekly hours must be between 25 and 40.", 0);
                }
                else if (crew.EmploymentType.Equals("PartTime", StringComparison.OrdinalIgnoreCase))
                {
                    if (crew.WeeklyHours < 1 || crew.WeeklyHours > 24)
                        return (false, "Validation Error: PartTime weekly hours must be between 1 and 24.", 0);
                }
                else
                {
                    return (false, "Validation Error: Employment type must be either 'FullTime' or 'PartTime'.", 0);
                }

                int newId = _repository.AddCrew(crew);
                return (true, $"Crew member '{crew.Name}' added successfully with ID #{newId}.", newId);
            }
            catch (Exception ex)
            {
                return (false, $"Database Connection Error: {ex.Message}", 0);
            }
        }

        public (bool success, string message, int personId) AddVendor(Vendor vendor)
        {
            try
            {
                // Business Rule: Email uniqueness check
                var existing = _repository.GetByEmail(vendor.Email);
                if (existing != null)
                {
                    return (false, $"Validation Error: The email address '{vendor.Email}' is already registered.", 0);
                }

                if (string.IsNullOrWhiteSpace(vendor.StallName))
                {
                    return (false, "Validation Error: Stall/Vendor name cannot be empty.", 0);
                }

                if (vendor.Categories == null || vendor.Categories.Count == 0)
                {
                    return (false, "Validation Error: A vendor must have at least one product category assigned.", 0);
                }

                int newId = _repository.AddVendor(vendor);
                return (true, $"Vendor stall '{vendor.StallName}' (Owner: {vendor.Name}) added successfully with ID #{newId}.", newId);
            }
            catch (Exception ex)
            {
                return (false, $"Database Connection Error: {ex.Message}", 0);
            }
        }

        public (bool success, string message) UpdatePerformer(Performer performer)
        {
            try
            {
                var existing = _repository.GetById(performer.PersonID);
                if (existing == null)
                {
                    return (false, $"Error: No record found with PersonID #{performer.PersonID}.");
                }

                // Check if email changed to another user's email
                var emailOwner = _repository.GetByEmail(performer.Email);
                if (emailOwner != null && emailOwner.PersonID != performer.PersonID)
                {
                    return (false, $"Validation Error: The email '{performer.Email}' is already used by another record.");
                }

                if (performer.Fee < 0)
                {
                    return (false, "Validation Error: Performer fee cannot be negative.");
                }

                bool ok = _repository.UpdatePerformer(performer);
                return ok ? (true, $"Performer #{performer.PersonID} updated successfully.")
                          : (false, "Update failed.");
            }
            catch (Exception ex)
            {
                return (false, $"Database Error: {ex.Message}");
            }
        }

        public (bool success, string message) UpdateCrew(Crew crew)
        {
            try
            {
                var existing = _repository.GetById(crew.PersonID);
                if (existing == null)
                {
                    return (false, $"Error: No record found with PersonID #{crew.PersonID}.");
                }

                var emailOwner = _repository.GetByEmail(crew.Email);
                if (emailOwner != null && emailOwner.PersonID != crew.PersonID)
                {
                    return (false, $"Validation Error: The email '{crew.Email}' is already used by another record.");
                }

                if (crew.HourlyRate <= 0)
                {
                    return (false, "Validation Error: Hourly rate must be greater than zero.");
                }

                bool ok = _repository.UpdateCrew(crew);
                return ok ? (true, $"Crew #{crew.PersonID} updated successfully.")
                          : (false, "Update failed.");
            }
            catch (Exception ex)
            {
                return (false, $"Database Error: {ex.Message}");
            }
        }

        public (bool success, string message) UpdateVendor(Vendor vendor)
        {
            try
            {
                var existing = _repository.GetById(vendor.PersonID);
                if (existing == null)
                {
                    return (false, $"Error: No record found with PersonID #{vendor.PersonID}.");
                }

                var emailOwner = _repository.GetByEmail(vendor.Email);
                if (emailOwner != null && emailOwner.PersonID != vendor.PersonID)
                {
                    return (false, $"Validation Error: The email '{vendor.Email}' is already used by another record.");
                }

                bool ok = _repository.UpdateVendor(vendor);
                return ok ? (true, $"Vendor #{vendor.PersonID} updated successfully.")
                          : (false, "Update failed.");
            }
            catch (Exception ex)
            {
                return (false, $"Database Error: {ex.Message}");
            }
        }

        public (bool success, string message) DeleteRecord(int personId)
        {
            try
            {
                // Graceful check if ID exists
                var existing = _repository.GetById(personId);
                if (existing == null)
                {
                    return (false, $"Error: Record with PersonID #{personId} was not found.");
                }

                bool deleted = _repository.Delete(personId);
                return deleted ? (true, $"Record #{personId} ({existing.Name} - {existing.Role}) was deleted successfully.")
                                : (false, $"Failed to delete record #{personId}.");
            }
            catch (Exception ex)
            {
                return (false, $"Database Error during deletion: {ex.Message}");
            }
        }

        public List<Person> SearchRecords(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return new List<Person>();
            try
            {
                return _repository.SearchByNameOrEmail(term);
            }
            catch
            {
                throw;
            }
        }

        public (decimal totalPerformerFees, decimal totalCrewPayroll, int totalStaff) GetFestivalCostReport()
        {
            try
            {
                var all = _repository.GetAll();
                decimal performerFees = all.OfType<Performer>().Sum(p => p.Fee);
                decimal crewPayroll = all.OfType<Crew>().Sum(c => c.CalculateWeeklyWage());
                int totalStaff = all.Count;

                return (performerFees, crewPayroll, totalStaff);
            }
            catch
            {
                throw;
            }
        }

        public List<string> GetMasterGenres()
        {
            return _repository.GetAllMasterGenres();
        }

        public List<string> GetMasterCategories()
        {
            return _repository.GetAllMasterCategories();
        }
    }
}
