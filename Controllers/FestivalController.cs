using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FestivalOperations.Models;
using FestivalOperations.Services;
using FestivalOperations.Views;

namespace FestivalOperations.Controllers
{
    /// <summary>
    /// Controller in the MVC architectural pattern.
    /// Manages the application workflow and user actions.
    /// Strict Architectural Separation:
    /// - Does NOT execute raw SQL commands.
    /// - Interacts with UI exclusively via ConsoleView.
    /// - Interacts with domain logic exclusively via IPersonService.
    /// </summary>
    public class FestivalController
    {
        private readonly IPersonService _service;
        private readonly ConsoleView _view;

        public FestivalController(IPersonService service, ConsoleView view)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _view = view ?? throw new ArgumentNullException(nameof(view));
        }

        /// <summary>
        /// Main application loop.
        /// </summary>
        public void Run()
        {
            bool running = true;
            while (running)
            {
                _view.DisplayBanner();
                int choice = _view.ShowMainMenu();

                switch (choice)
                {
                    case 1:
                        HandleAddRecord();
                        break;
                    case 2:
                        HandleViewAll();
                        break;
                    case 3:
                        HandleViewByRole();
                        break;
                    case 4:
                        HandleEditRecord();
                        break;
                    case 5:
                        HandleDeleteRecord();
                        break;
                    case 6:
                        HandleSearch();
                        break;
                    case 7:
                        HandleCostReport();
                        break;
                    case 8:
                        HandleExportCsv();
                        break;
                    case 0:
                        running = false;
                        _view.DisplayInfo("Exiting Festival Operations System. Goodbye!");
                        break;
                }

                if (running)
                {
                    _view.Pause();
                }
            }
        }

        // ---------------------------------------------------------
        // Action Handlers
        // ---------------------------------------------------------

        private void HandleAddRecord()
        {
            string role = _view.SelectRolePrompt();
            switch (role)
            {
                case "Performer":
                    var perf = _view.PromptNewPerformer();
                    var (pSuccess, pMsg, _) = _service.AddPerformer(perf);
                    if (pSuccess) _view.DisplaySuccess(pMsg);
                    else _view.DisplayError(pMsg);
                    break;

                case "Crew":
                    var crew = _view.PromptNewCrew();
                    var (cSuccess, cMsg, _) = _service.AddCrew(crew);
                    if (cSuccess) _view.DisplaySuccess(cMsg);
                    else _view.DisplayError(cMsg);
                    break;

                case "Vendor":
                    var vendor = _view.PromptNewVendor();
                    var (vSuccess, vMsg, _) = _service.AddVendor(vendor);
                    if (vSuccess) _view.DisplaySuccess(vMsg);
                    else _view.DisplayError(vMsg);
                    break;
            }
        }

        private void HandleViewAll()
        {
            var records = _service.GetAllRecords();
            _view.DisplayPersonList(records, "ALL FESTIVAL PARTICIPANTS");
        }

        private void HandleViewByRole()
        {
            string role = _view.SelectRolePrompt();
            var records = _service.GetRecordsByRole(role);
            _view.DisplayPersonList(records, $"{role.ToUpperInvariant()} DIRECTORY");
        }

        private void HandleEditRecord()
        {
            int personId = InputValidator.ReadIntInRange("Enter PersonID to edit: ", 1, int.MaxValue);
            var person = _service.GetRecordById(personId);

            // Graceful handling of ID not found
            if (person == null)
            {
                _view.DisplayError($"No record found with PersonID #{personId}.");
                return;
            }

            Console.WriteLine("\n[Current Record Details]");
            _view.DisplaySingleRecord(person);

            // Common updates
            string newName = InputValidator.ReadOptionalString("Name", person.Name);
            string newTel = InputValidator.ReadOptionalString("Telephone", person.Telephone);
            string newEmail = InputValidator.ReadOptionalEmail("Email", person.Email);

            person.Name = newName;
            person.Telephone = newTel;
            person.Email = newEmail;

            if (person is Performer perf)
            {
                decimal newFee = InputValidator.ReadOptionalNonNegativeDecimal("Performance Fee ($)", perf.Fee);
                perf.Fee = newFee;

                if (InputValidator.ReadConfirmation("Do you want to replace genres?"))
                {
                    var updatedGenres = new List<string>();
                    Console.WriteLine("Enter new genres (blank line to stop):");
                    while (true)
                    {
                        Console.Write($"Genre #{updatedGenres.Count + 1}: ");
                        string? g = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(g))
                        {
                            if (updatedGenres.Count == 0)
                            {
                                Console.WriteLine(">> At least one genre is required!");
                                continue;
                            }
                            break;
                        }
                        updatedGenres.Add(g.Trim());
                    }
                    perf.Genres = updatedGenres;
                }

                var (success, msg) = _service.UpdatePerformer(perf);
                if (success) _view.DisplaySuccess(msg);
                else _view.DisplayError(msg);
            }
            else if (person is Crew crew)
            {
                decimal newRate = InputValidator.ReadOptionalPositiveDecimal("Hourly Rate ($)", crew.HourlyRate);
                crew.HourlyRate = newRate;

                Console.WriteLine($"Current Employment: {crew.EmploymentType} ({crew.WeeklyHours} hrs/wk)");
                if (InputValidator.ReadConfirmation("Change employment type or hours?"))
                {
                    Console.WriteLine("1. FullTime (25 - 40 hrs)\n2. PartTime (1 - 24 hrs)");
                    int typeChoice = InputValidator.ReadIntInRange("Type (1-2): ", 1, 2);
                    string empType = typeChoice == 1 ? "FullTime" : "PartTime";
                    int min = empType == "FullTime" ? 25 : 1;
                    int max = empType == "FullTime" ? 40 : 24;
                    int hours = InputValidator.ReadIntInRange($"Hours ({min}-{max}): ", min, max);

                    crew.SetEmploymentDetails(empType, hours);
                }

                var (success, msg) = _service.UpdateCrew(crew);
                if (success) _view.DisplaySuccess(msg);
                else _view.DisplayError(msg);
            }
            else if (person is Vendor vendor)
            {
                string newStall = InputValidator.ReadOptionalString("Stall / Business Name", vendor.StallName);
                vendor.StallName = newStall;

                if (InputValidator.ReadConfirmation("Do you want to replace product categories?"))
                {
                    var updatedCats = new List<string>();
                    Console.WriteLine("Enter new categories (blank line to stop):");
                    while (true)
                    {
                        Console.Write($"Category #{updatedCats.Count + 1}: ");
                        string? c = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(c))
                        {
                            if (updatedCats.Count == 0)
                            {
                                Console.WriteLine(">> At least one category is required!");
                                continue;
                            }
                            break;
                        }
                        updatedCats.Add(c.Trim());
                    }
                    vendor.Categories = updatedCats;
                }

                var (success, msg) = _service.UpdateVendor(vendor);
                if (success) _view.DisplaySuccess(msg);
                else _view.DisplayError(msg);
            }
        }

        private void HandleDeleteRecord()
        {
            int personId = InputValidator.ReadIntInRange("Enter PersonID to delete: ", 1, int.MaxValue);
            var person = _service.GetRecordById(personId);

            // Graceful handling of ID not found
            if (person == null)
            {
                _view.DisplayError($"Cannot delete: No record found with PersonID #{personId}.");
                return;
            }

            Console.WriteLine("\n[Record to be deleted]");
            _view.DisplaySingleRecord(person);

            // Mandatory confirmation before deleting
            bool confirmed = InputValidator.ReadConfirmation($"Are you sure you want to permanently delete record #{personId} ({person.Name})?");
            if (!confirmed)
            {
                _view.DisplayInfo("Deletion cancelled by user.");
                return;
            }

            var (success, msg) = _service.DeleteRecord(personId);
            if (success) _view.DisplaySuccess(msg);
            else _view.DisplayError(msg);
        }

        private void HandleSearch()
        {
            string query = InputValidator.ReadNonEmptyString("Enter search keyword (Name or Email): ");
            var matches = _service.SearchRecords(query);
            _view.DisplayPersonList(matches, $"SEARCH RESULTS FOR '{query}'");
        }

        private void HandleCostReport()
        {
            var (fees, payroll, total) = _service.GetFestivalCostReport();
            Console.WriteLine("\n================ [ FESTIVAL OPERATIONS REPORT ] ================");
            Console.WriteLine($"Total Personnel Registered : {total}");
            Console.WriteLine($"Total Performer Fees       : {fees:C}");
            Console.WriteLine($"Estimated Weekly Crew Pay  : {payroll:C}");
            Console.WriteLine($"Estimated Total Cost (1 wk): {(fees + payroll):C}");
            Console.WriteLine("================================================================");
        }

        private void HandleExportCsv()
        {
            var records = _service.GetAllRecords();
            if (records.Count == 0)
            {
                _view.DisplayInfo("No records available to export.");
                return;
            }

            string filePath = "festival_export.csv";
            try
            {
                using var writer = new StreamWriter(filePath);
                writer.WriteLine("PersonID,Role,Name,Telephone,Email,SpecificDetails");
                foreach (var p in records)
                {
                    string details = p switch
                    {
                        Performer perf => $"Fee: {perf.Fee} | Genres: {string.Join(";", perf.Genres)}",
                        Crew crew => $"Type: {crew.EmploymentType} | Rate: {crew.HourlyRate} | Hours: {crew.WeeklyHours}",
                        Vendor v => $"Stall: {v.StallName} | Categories: {string.Join(";", v.Categories)}",
                        _ => ""
                    };
                    writer.WriteLine($"{p.PersonID},\"{p.Role}\",\"{p.Name}\",\"{p.Telephone}\",\"{p.Email}\",\"{details}\"");
                }
                _view.DisplaySuccess($"Exported {records.Count} records successfully to '{Path.GetFullPath(filePath)}'.");
            }
            catch (Exception ex)
            {
                _view.DisplayError($"Failed to export CSV: {ex.Message}");
            }
        }
    }
}
