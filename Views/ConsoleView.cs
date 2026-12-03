using System;
using System.Collections.Generic;
using FestivalOperations.Models;

namespace FestivalOperations.Views
{
    /// <summary>
    /// Presentation Layer (View).
    /// Strict adherence to MVC / 3-Tier Separation:
    /// - Contains ONLY console input/output logic.
    /// - Does NOT execute SQL or access the database.
    /// - Does NOT execute business logic validation.
    /// </summary>
    public class ConsoleView
    {
        public void DisplayBanner()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"==========================================================================");
            Console.WriteLine(@"        3-DAY MUSIC FESTIVAL OPERATIONS MANAGEMENT SYSTEM (COMP1551)      ");
            Console.WriteLine(@"==========================================================================");
            Console.ResetColor();
        }

        public int ShowMainMenu()
        {
            Console.WriteLine("\n[ MAIN OPERATIONS MENU ]");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine(" 1. Add a new record (Performer / Crew / Vendor)");
            Console.WriteLine(" 2. View all records");
            Console.WriteLine(" 3. View records by role (Performer / Crew / Vendor)");
            Console.WriteLine(" 4. Edit an existing record by PersonID");
            Console.WriteLine(" 5. Delete an existing record by PersonID");
            Console.WriteLine(" 6. Search records by Name or Email (Extension)");
            Console.WriteLine(" 7. View Festival Financial & Staffing Report (Extension)");
            Console.WriteLine(" 8. Export All Records to CSV (Extension)");
            Console.WriteLine(" 0. Exit System");
            Console.WriteLine("------------------------------------------");

            return InputValidator.ReadIntInRange("Select an option (0-8): ", 0, 8);
        }

        public string SelectRolePrompt()
        {
            Console.WriteLine("\nSelect Role:");
            Console.WriteLine(" 1. Performer (Artists / DJs)");
            Console.WriteLine(" 2. Crew (Stage, Sound, Security, Volunteers)");
            Console.WriteLine(" 3. Vendor (Food, Merch stalls)");
            int choice = InputValidator.ReadIntInRange("Choose role (1-3): ", 1, 3);
            return choice switch
            {
                1 => "Performer",
                2 => "Crew",
                3 => "Vendor",
                _ => "Performer"
            };
        }

        public void DisplayPersonList(List<Person> persons, string title = "FESTIVAL RECORDS")
        {
            Console.WriteLine($"\n==================== [ {title} ] ====================");
            if (persons == null || persons.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No records found.");
                Console.ResetColor();
                return;
            }

            Console.WriteLine($"Total records: {persons.Count}\n");
            foreach (var person in persons)
            {
                // POLYMORPHISM IN ACTION: Calls overridden GetSummary() method
                Console.WriteLine(person.GetSummary());
            }
            Console.WriteLine("--------------------------------------------------------------------------");
        }

        public void DisplaySingleRecord(Person person)
        {
            // POLYMORPHISM IN ACTION: Calls overridden DisplayDetails() method
            person.DisplayDetails();
        }

        public Performer PromptNewPerformer()
        {
            Console.WriteLine("\n--- Enter New Performer Details ---");
            string name = InputValidator.ReadNonEmptyString("Full Name / Stage Name: ");
            string tel = InputValidator.ReadNonEmptyString("Telephone: ");
            string email = InputValidator.ReadEmail("Email: ");
            decimal fee = InputValidator.ReadNonNegativeDecimal("Performance Fee ($): ");

            Console.WriteLine("\nEnter Genres (enter each genre and press Enter. Enter empty line when finished):");
            var genres = new List<string>();
            while (true)
            {
                Console.Write($"Genre #{genres.Count + 1}: ");
                string? line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                {
                    if (genres.Count == 0)
                    {
                        Console.WriteLine(">> You must enter at least one genre!");
                        continue;
                    }
                    break;
                }
                genres.Add(line.Trim());
            }

            return new Performer(0, name, tel, email, fee, genres);
        }

        public Crew PromptNewCrew()
        {
            Console.WriteLine("\n--- Enter New Crew Details ---");
            string name = InputValidator.ReadNonEmptyString("Full Name: ");
            string tel = InputValidator.ReadNonEmptyString("Telephone: ");
            string email = InputValidator.ReadEmail("Email: ");

            Console.WriteLine("Select Employment Type:");
            Console.WriteLine(" 1. FullTime (25 - 40 hours/week)");
            Console.WriteLine(" 2. PartTime (1 - 24 hours/week)");
            int typeChoice = InputValidator.ReadIntInRange("Choice (1-2): ", 1, 2);
            string empType = typeChoice == 1 ? "FullTime" : "PartTime";

            decimal rate = InputValidator.ReadPositiveDecimal("Hourly Rate ($): ");

            int minHours = empType == "FullTime" ? 25 : 1;
            int maxHours = empType == "FullTime" ? 40 : 24;
            int hours = InputValidator.ReadIntInRange($"Weekly Hours ({minHours} - {maxHours}): ", minHours, maxHours);

            return new Crew(0, name, tel, email, rate, empType, hours);
        }

        public Vendor PromptNewVendor()
        {
            Console.WriteLine("\n--- Enter New Vendor Details ---");
            string contactName = InputValidator.ReadNonEmptyString("Contact Person Name: ");
            string stallName = InputValidator.ReadNonEmptyString("Stall / Business Name: ");
            string tel = InputValidator.ReadNonEmptyString("Telephone: ");
            string email = InputValidator.ReadEmail("Email: ");

            Console.WriteLine("\nEnter Product Categories (enter each category and press Enter. Empty line to finish):");
            var categories = new List<string>();
            while (true)
            {
                Console.Write($"Category #{categories.Count + 1}: ");
                string? line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                {
                    if (categories.Count == 0)
                    {
                        Console.WriteLine(">> You must enter at least one product category!");
                        continue;
                    }
                    break;
                }
                categories.Add(line.Trim());
            }

            return new Vendor(0, contactName, tel, email, stallName, categories);
        }

        public void DisplaySuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[SUCCESS] {message}");
            Console.ResetColor();
        }

        public void DisplayError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[ERROR] {message}");
            Console.ResetColor();
        }

        public void DisplayInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n[INFO] {message}");
            Console.ResetColor();
        }

        public void Pause()
        {
            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey(true);
        }
    }
}
