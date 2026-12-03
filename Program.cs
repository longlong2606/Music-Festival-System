using System;
using System.Windows.Forms;
using FestivalOperations.Controllers;
using FestivalOperations.DataAccess;
using FestivalOperations.Services;
using FestivalOperations.Views;

namespace FestivalOperations
{
    /// <summary>
    /// Entry point of the 3-Day Music Festival Operations Management System.
    /// Dual Interface Support:
    /// - Windows Forms GUI (Visual Studio and Desktop mode)
    /// - Interactive Console Interface (Coursework requirement)
    /// </summary>
    public static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            Console.Title = "Music Festival Operations System - COMP1551";
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Initialize standard Windows Forms settings
            ApplicationConfiguration.Initialize();

            // Test and check database connection
            if (!DbConnectionFactory.TestConnection(out string dbError))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("[WARNING] Could not connect to MySQL server with default settings:");
                Console.WriteLine($"Message: {dbError}");
                Console.WriteLine("\nDefault MySQL Connection: " + DbConnectionFactory.ConnectionString);
                Console.Write("Enter custom connection string (or press Enter to continue): ");
                Console.ResetColor();

                string? customConn = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(customConn))
                {
                    DbConnectionFactory.ConnectionString = customConn.Trim();
                }
            }

            // Dependency Injection / Composition Root
            IPersonRepository repository = new PersonRepository();
            IPersonService service = new PersonService(repository);

            // Check if command line argument specifies mode
            bool forceConsole = false;
            bool forceGui = false;
            foreach (var arg in args)
            {
                if (arg.Equals("--console", StringComparison.OrdinalIgnoreCase) || arg.Equals("-c", StringComparison.OrdinalIgnoreCase))
                    forceConsole = true;
                if (arg.Equals("--gui", StringComparison.OrdinalIgnoreCase) || arg.Equals("-g", StringComparison.OrdinalIgnoreCase))
                    forceGui = true;
            }

            if (forceGui)
            {
                RunWinForms(service);
                return;
            }

            if (forceConsole)
            {
                RunConsole(service);
                return;
            }

            // Interactive Selector (Prompt user so they can choose either mode!)
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==========================================================================");
            Console.WriteLine("        3-DAY MUSIC FESTIVAL OPERATIONS MANAGEMENT SYSTEM (COMP1551)      ");
            Console.WriteLine("==========================================================================");
            Console.ResetColor();
            Console.WriteLine("\nSelect User Interface Mode:");
            Console.WriteLine("  1. Windows Forms GUI (Interactive Desktop Window)");
            Console.WriteLine("  2. Console Menu Interface (Standard Coursework Specification)");
            Console.WriteLine("  0. Exit");
            Console.Write("\nChoose mode [Press 1 or 2, default is 1]: ");

            string? choice = Console.ReadLine()?.Trim();

            if (choice == "2")
            {
                RunConsole(service);
            }
            else if (choice == "0")
            {
                Console.WriteLine("Exiting application.");
            }
            else
            {
                // Default is WinForms
                RunWinForms(service);
            }
        }

        private static void RunWinForms(IPersonService service)
        {
            Application.Run(new MainForm(service));
        }

        private static void RunConsole(IPersonService service)
        {
            ConsoleView view = new ConsoleView();
            FestivalController controller = new FestivalController(service, view);
            controller.Run();
        }
    }
}
