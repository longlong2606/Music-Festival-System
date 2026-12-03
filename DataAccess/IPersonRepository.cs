using System.Collections.Generic;
using FestivalOperations.Models;

namespace FestivalOperations.DataAccess
{
    /// <summary>
    /// Interface defining the contract for Data Access Layer (Repository Pattern).
    /// Decouples Business Layer from raw database queries.
    /// </summary>
    public interface IPersonRepository
    {
        List<Person> GetAll();
        Person? GetById(int personId);
        Person? GetByEmail(string email);
        List<Person> GetByRole(string role);
        
        int AddPerformer(Performer performer);
        int AddCrew(Crew crew);
        int AddVendor(Vendor vendor);

        bool UpdatePerformer(Performer performer);
        bool UpdateCrew(Crew crew);
        bool UpdateVendor(Vendor vendor);

        bool Delete(int personId);

        List<string> GetAllMasterGenres();
        List<string> GetAllMasterCategories();

        List<Person> SearchByNameOrEmail(string term);
    }
}
