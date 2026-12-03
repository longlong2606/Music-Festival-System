using System;
using System.Collections.Generic;

namespace FestivalOperations.Models
{
    /// <summary>
    /// Represents a Vendor (food, beverage, merchandise stall operator) in the festival.
    /// Demonstrates INHERITANCE, ENCAPSULATION, and POLYMORPHISM.
    /// </summary>
    public class Vendor : Person
    {
        // ---------------------------------------------------------
        // Private backing fields (ENCAPSULATION)
        // ---------------------------------------------------------
        private string _stallName = string.Empty;
        private List<string> _categories = new();

        // ---------------------------------------------------------
        // Constructors
        // ---------------------------------------------------------

        /// <summary>
        /// Default constructor.
        /// </summary>
        public Vendor()
        {
            Role = "Vendor";
        }

        /// <summary>
        /// Parameterized constructor for Vendor.
        /// </summary>
        public Vendor(int personId, string name, string telephone, string email, string stallName, List<string>? categories = null)
            : base(personId, name, telephone, email, "Vendor")
        {
            StallName = stallName;
            if (categories != null)
            {
                Categories = categories;
            }
        }

        // ---------------------------------------------------------
        // Public Properties with validation (ENCAPSULATION)
        // ---------------------------------------------------------

        /// <summary>
        /// Business or Stall name. Cannot be empty.
        /// </summary>
        public string StallName
        {
            get => _stallName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Stall / Vendor name cannot be empty.");
                _stallName = value.Trim();
            }
        }

        /// <summary>
        /// Product categories sold by this vendor.
        /// One vendor can have more than one product category.
        /// </summary>
        public List<string> Categories
        {
            get => _categories;
            set
            {
                _categories = value ?? new List<string>();
            }
        }

        // ---------------------------------------------------------
        // Polymorphic Method Overrides (POLYMORPHISM)
        // ---------------------------------------------------------

        /// <summary>
        /// Displays comprehensive vendor details.
        /// </summary>
        public override void DisplayDetails()
        {
            Console.WriteLine("==================================================");
            Console.WriteLine($"[VENDOR RECORD] ID: {PersonID}");
            Console.WriteLine($"Contact Name: {Name}");
            Console.WriteLine($"Stall Name  : {StallName}");
            Console.WriteLine($"Telephone   : {Telephone}");
            Console.WriteLine($"Email       : {Email}");
            Console.WriteLine($"Role        : {Role}");
            Console.WriteLine($"Categories  : {(Categories.Count > 0 ? string.Join(", ", Categories) : "None assigned")}");
            Console.WriteLine("==================================================");
        }

        /// <summary>
        /// Returns a formatted summary line for table display.
        /// </summary>
        public override string GetSummary()
        {
            string catText = Categories.Count > 0 ? string.Join(", ", Categories) : "N/A";
            return $"[ID: {PersonID, -4}] Vendor: {StallName, -20} (Contact: {Name}) | Categories: {catText}";
        }
    }
}
