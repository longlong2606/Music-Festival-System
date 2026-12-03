using System;

namespace FestivalOperations.Models
{
 
    public class Crew : Person
    {
        // ---------------------------------------------------------
        // Private backing fields (ENCAPSULATION)
        // ---------------------------------------------------------
        private decimal _hourlyRate;
        private string _employmentType = "FullTime";
        private int _weeklyHours;

        // ---------------------------------------------------------
        // Constructors
        // ---------------------------------------------------------

        /// <summary>
        /// Default constructor.
        /// </summary>
        public Crew()
        {
            Role = "Crew";
        }

        /// <summary>
        /// Parameterized constructor for Crew member.
        /// </summary>
        public Crew(int personId, string name, string telephone, string email, decimal hourlyRate, string employmentType, int weeklyHours)
            : base(personId, name, telephone, email, "Crew")
        {
            HourlyRate = hourlyRate;
            SetEmploymentDetails(employmentType, weeklyHours);
        }

        // ---------------------------------------------------------
        // Public Properties with validation (ENCAPSULATION)
        // ---------------------------------------------------------

        /// <summary>
        /// Hourly pay rate. Must be strictly positive (> 0).
        /// </summary>
        public decimal HourlyRate
        {
            get => _hourlyRate;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Hourly rate must be greater than 0.");
                _hourlyRate = value;
            }
        }

        /// <summary>
        /// Employment type: either 'FullTime' or 'PartTime'.
        /// </summary>
        public string EmploymentType
        {
            get => _employmentType;
            private set
            {
                string normalized = value.Trim();
                if (!normalized.Equals("FullTime", StringComparison.OrdinalIgnoreCase) &&
                    !normalized.Equals("PartTime", StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("Employment type must be either 'FullTime' or 'PartTime'.");
                }
                _employmentType = normalized.Equals("FullTime", StringComparison.OrdinalIgnoreCase) ? "FullTime" : "PartTime";
            }
        }

        /// <summary>
        /// Weekly working hours.
        /// Must be within the sensible range according to employment type:
        /// - FullTime: 25 - 40 hours
        /// - PartTime: 1 - 24 hours
        /// </summary>
        public int WeeklyHours
        {
            get => _weeklyHours;
            private set => _weeklyHours = value;
        }

        /// <summary>
        /// Sets and validates employment type and weekly hours atomically.
        /// Enforces business rule: FullTime (25-40), PartTime (1-24).
        /// </summary>
        /// <param name="type">FullTime or PartTime.</param>
        /// <param name="hours">Weekly hours.</param>
        public void SetEmploymentDetails(string type, int hours)
        {
            EmploymentType = type;
            if (_employmentType == "FullTime")
            {
                if (hours < 25 || hours > 40)
                    throw new ArgumentException("FullTime crew weekly hours must be between 25 and 40.");
            }
            else // PartTime
            {
                if (hours < 1 || hours > 24)
                    throw new ArgumentException("PartTime crew weekly hours must be between 1 and 24.");
            }
            _weeklyHours = hours;
        }

        /// <summary>
        /// Calculates weekly estimated wage for this crew member.
        /// </summary>
        public decimal CalculateWeeklyWage()
        {
            return _hourlyRate * _weeklyHours;
        }

        // ---------------------------------------------------------
        // Polymorphic Method Overrides (POLYMORPHISM)
        // ---------------------------------------------------------

        /// <summary>
        /// Displays full crew member operational details.
        /// </summary>
        public override void DisplayDetails()
        {
            Console.WriteLine("==================================================");
            Console.WriteLine($"[CREW RECORD] ID: {PersonID}");
            Console.WriteLine($"Name            : {Name}");
            Console.WriteLine($"Telephone       : {Telephone}");
            Console.WriteLine($"Email           : {Email}");
            Console.WriteLine($"Role            : {Role}");
            Console.WriteLine($"Employment Type : {EmploymentType}");
            Console.WriteLine($"Hourly Rate ($) : {HourlyRate:C}");
            Console.WriteLine($"Weekly Hours    : {WeeklyHours} hrs/week");
            Console.WriteLine($"Est. Weekly Pay : {CalculateWeeklyWage():C}");
            Console.WriteLine("==================================================");
        }

        /// <summary>
        /// Returns a formatted summary line for table display.
        /// </summary>
        public override string GetSummary()
        {
            return $"[ID: {PersonID, -4}] Crew: {Name, -20} | Type: {EmploymentType, -8} | Rate: {HourlyRate, 6:C}/h | Hours: {WeeklyHours, 2}h | Est. Pay: {CalculateWeeklyWage(), 8:C}";
        }
    }
}
