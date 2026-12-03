using System;
using System.Collections.Generic;

namespace FestivalOperations.Models
{
    public class Performer : Person
    {
        // ---------------------------------------------------------
        // Private backing fields (ENCAPSULATION)
        // ---------------------------------------------------------
        private decimal _fee;
        private List<string> _genres = new();

        // ---------------------------------------------------------
        // Constructors
        // ---------------------------------------------------------

        /// <summary>
        /// Default constructor.
        /// </summary>
        public Performer()
        {
            Role = "Performer";
        }

        /// <summary>
        /// Parameterized constructor for Performer.
        /// </summary>
        public Performer(int personId, string name, string telephone, string email, decimal fee, List<string>? genres = null)
            : base(personId, name, telephone, email, "Performer")
        {
            Fee = fee;
            if (genres != null)
            {
                Genres = genres;
            }
        }

        // ---------------------------------------------------------
        // Public Properties with validation (ENCAPSULATION)
        // ---------------------------------------------------------

        /// <summary>
        /// Performance fee for the artist. Must be greater than or equal to 0.
        /// </summary>
        public decimal Fee
        {
            get => _fee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Performer fee cannot be negative.");
                _fee = value;
            }
        }

        /// <summary>
        /// List of genres associated with this performer.
        /// One performer can have more than one genre.
        /// </summary>
        public List<string> Genres
        {
            get => _genres;
            set
            {
                _genres = value ?? new List<string>();
            }
        }

        // ---------------------------------------------------------
        // Polymorphic Method Overrides (POLYMORPHISM)
        // ---------------------------------------------------------

        /// <summary>
        /// Displays full details of the performer including their performance fee and genres.
        /// </summary>
        public override void DisplayDetails()
        {
            Console.WriteLine("==================================================");
            Console.WriteLine($"[PERFORMER RECORD] ID: {PersonID}");
            Console.WriteLine($"Name      : {Name}");
            Console.WriteLine($"Telephone : {Telephone}");
            Console.WriteLine($"Email     : {Email}");
            Console.WriteLine($"Role      : {Role}");
            Console.WriteLine($"Fee ($)   : {Fee:C}");
            Console.WriteLine($"Genres    : {(Genres.Count > 0 ? string.Join(", ", Genres) : "None assigned")}");
            Console.WriteLine("==================================================");
        }

        /// <summary>
        /// Returns a formatted summary line for table display.
        /// </summary>
        public override string GetSummary()
        {
            string genreText = Genres.Count > 0 ? string.Join(", ", Genres) : "N/A";
            return $"[ID: {PersonID, -4}] Performer: {Name, -20} | Fee: {Fee, 10:C} | Genres: {genreText}";
        }
    }
}
