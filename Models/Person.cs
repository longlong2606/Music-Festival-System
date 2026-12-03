using System;

namespace FestivalOperations.Models
{
    public abstract class Person
    {
        private int _personId;
        private string _name = string.Empty;
        private string _telephone = string.Empty;
        private string _email = string.Empty;
        private string _role = string.Empty;

        // ---------------------------------------------------------
        // Constructors
        // ---------------------------------------------------------

        /// <summary>
        /// Default constructor.
        /// </summary>
        protected Person()
        {
        }

        /// <summary>
        /// Parameterized constructor to initialize common person attributes with validation.
        /// </summary>
        /// <param name="personId">Unique ID of the person (from DB or 0 if new).</param>
        /// <param name="name">Full name of the person.</param>
        /// <param name="telephone">Contact telephone number.</param>
        /// <param name="email">Unique email address.</param>
        /// <param name="role">Role of the person (Performer, Crew, Vendor).</param>
        protected Person(int personId, string name, string telephone, string email, string role)
        {
            PersonID = personId;
            Name = name;
            Telephone = telephone;
            Email = email;
            Role = role;
        }

        // ---------------------------------------------------------
        // Public Properties with validation (ENCAPSULATION)
        // ---------------------------------------------------------

        /// <summary>
        /// Gets or sets the PersonID.
        /// </summary>
        public int PersonID
        {
            get => _personId;
            set
            {
                if (value < 0)
                    throw new ArgumentException("PersonID cannot be negative.");
                _personId = value;
            }
        }

        /// <summary>
        /// Gets or sets the full name. Cannot be null, empty, or whitespace.
        /// </summary>
        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name cannot be null or empty.");
                _name = value.Trim();
            }
        }

        /// <summary>
        /// Gets or sets the telephone number.
        /// </summary>
        public string Telephone
        {
            get => _telephone;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Telephone cannot be empty.");
                _telephone = value.Trim();
            }
        }

        /// <summary>
        /// Gets or sets the email address. Must be a valid email format and cannot be empty.
        /// </summary>
        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Email cannot be empty.");
                if (!value.Contains("@") || !value.Contains("."))
                    throw new ArgumentException("Email must contain '@' and a valid domain.");
                _email = value.Trim().ToLowerInvariant();
            }
        }

        /// <summary>
        /// Gets or sets the role of the person (Performer, Crew, Vendor).
        /// </summary>
        public string Role
        {
            get => _role;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Role cannot be empty.");
                _role = value.Trim();
            }
        }

        // ---------------------------------------------------------
        // Polymorphic Abstract Methods (POLYMORPHISM)
        // ---------------------------------------------------------

        /// <summary>
        /// Polymorphic method: displays comprehensive information specific to each role.
        /// Must be overridden by derived classes (Performer, Crew, Vendor).
        /// </summary>
        public abstract void DisplayDetails();

        /// <summary>
        /// Polymorphic method: returns a formatted single-line summary for table views.
        /// </summary>
        public abstract string GetSummary();
    }
}
