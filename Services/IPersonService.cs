using System.Collections.Generic;
using FestivalOperations.Models;

namespace FestivalOperations.Services
{
    /// <summary>
    /// Contract for the Business Logic Layer (BLL).
    /// Enforces business rules and validation logic independently of UI and Database.
    /// </summary>
    public interface IPersonService
    {
        List<Person> GetAllRecords();
        Person? GetRecordById(int personId);
        List<Person> GetRecordsByRole(string role);

        (bool success, string message, int personId) AddPerformer(Performer performer);
        (bool success, string message, int personId) AddCrew(Crew crew);
        (bool success, string message, int personId) AddVendor(Vendor vendor);

        (bool success, string message) UpdatePerformer(Performer performer);
        (bool success, string message) UpdateCrew(Crew crew);
        (bool success, string message) UpdateVendor(Vendor vendor);

        (bool success, string message) DeleteRecord(int personId);

        List<Person> SearchRecords(string term);
        (decimal totalPerformerFees, decimal totalCrewPayroll, int totalStaff) GetFestivalCostReport();
        List<string> GetMasterGenres();
        List<string> GetMasterCategories();
    }
}
