using System;
using System.Linq;
using LibrarySystem.Application;
using LibrarySystem.Domain.LibraryItems;
using LibrarySystem.Domain.Users;

namespace LibrarySystem.UI.ConsoleApp
{
    public sealed class Menu
    {
        private readonly Library _library;
        private User? _currentUser;

        /// <summary>
        /// Initializes a new instance of the Menu class.
        /// </summary>
        /// <param name="library">The library application service.</param>
        public Menu(Library library) => _library = library;

        /// <summary>
        /// Starts the interactive console menu loop.
        /// Displays appropriate menus based on the current user's role or lack thereof.
        /// </summary>
        public void Run()
        {
            while (true)
            {
                Console.Clear();
                if (_currentUser is null)
                {
                    if (!MainMenu()) return;
                }
                else if (_currentUser is Employee)
                {
                    EmployeeMenu();
                }
                else
                {
                    MemberMenu();
                }
            }
        }

        private bool MainMenu()
        {
            Console.WriteLine("=== Library System ===");
            Console.WriteLine("1) Browse available items");
            Console.WriteLine("2) Borrow item (requires login)");
            Console.WriteLine("3) Employee login");
            Console.WriteLine("0) Exit");
            Console.Write("Choose: ");
            var c = Console.ReadLine();
            
            switch (c)
            {
                case "0": return false;
                case "1": ShowAvailable(); return true;
                case "2": BorrowAsUser(); return true;
                case "3": EmployeeLogin(); return true;
                default: Pause("Invalid choice."); return true;
            }
        }

        private void BorrowAsUser()
        {
            // Search for user
            Console.Write("Search by name or email: ");
            var query = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(query))
            {
                Console.WriteLine("Search cannot be empty.");
                Pause();
                return;
            }

            var users = _library.UserRegister
                .Where(u => u.Name.ToLowerInvariant().Contains(query) || u.Email.ToLowerInvariant().Contains(query))
                .ToList();

            if (!users.Any())
            {
                Console.WriteLine("No users found.");
                Pause();
                return;
            }

            Console.WriteLine("\n=== Search Results ===");
            for (int i = 0; i < users.Count; i++)
            {
                Console.WriteLine($"{i + 1}) {users[i].Name} <{users[i].Email}> [{users[i].GetType().Name}] - ID: {users[i].UserID}");
            }
            Console.Write($"Select user (1-{users.Count}): ");
            var input = Console.ReadLine()?.Trim() ?? "";
            if (!int.TryParse(input, out var idx) || idx < 1 || idx > users.Count)
            {
                Console.WriteLine($"✗ Invalid selection. Please enter a number between 1 and {users.Count}.");
                Pause();
                return;
            }

            var selectedUser = users[idx - 1];
            
            // Authenticate
            Console.Write("Enter password: ");
            var password = Console.ReadLine() ?? "";
            
            if (selectedUser.Password != password)
            {
                Console.WriteLine("✗ Invalid password.");
                Pause();
                return;
            }

            Console.WriteLine($"✓ Authenticated as {selectedUser.Name}");
            
            // Borrow item
            Console.Write("Enter ItemID to borrow: ");
            var itemId = Console.ReadLine() ?? "";
            Console.WriteLine(_library.CreateLoan(itemId, selectedUser.UserID, DateTime.Now));
            Pause();
        }

        private void EmployeeLogin()
        {
            Console.Write("Search employee by name or email: ");
            var query = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(query))
            {
                Console.WriteLine("Search cannot be empty.");
                Pause();
                return;
            }

            var employees = _library.UserRegister
                .OfType<Employee>()
                .Where(e => e.Name.ToLowerInvariant().Contains(query) || e.Email.ToLowerInvariant().Contains(query))
                .ToList();

            if (!employees.Any())
            {
                Console.WriteLine("No employees found.");
                Pause();
                return;
            }

            Console.WriteLine("\n=== Employee Search Results ===");
            for (int i = 0; i < employees.Count; i++)
            {
                Console.WriteLine($"{i + 1}) {employees[i].Name} <{employees[i].Email}> - ID: {employees[i].UserID}");
            }
            Console.Write($"Select employee (1-{employees.Count}): ");
            var input = Console.ReadLine()?.Trim() ?? "";
            if (!int.TryParse(input, out var idx) || idx < 1 || idx > employees.Count)
            {
                Console.WriteLine($"✗ Invalid selection. Please enter a number between 1 and {employees.Count}.");
                Pause();
                return;
            }

            var selectedEmployee = employees[idx - 1];
            
            // Authenticate
            Console.Write("Enter password: ");
            var password = Console.ReadLine() ?? "";
            
            if (selectedEmployee.Password != password)
            {
                Console.WriteLine("✗ Invalid password.");
                Pause();
                return;
            }

            _currentUser = selectedEmployee;
            Console.WriteLine($"✓ Logged in as {_currentUser.Name} ({_currentUser.UserID}).");
            Pause();
        }

        private void MemberMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== Member Menu ({_currentUser!.Name}, {_currentUser.UserID}) ===");
                Console.WriteLine("1) Browse available items");
                Console.WriteLine("2) Loan item");
                Console.WriteLine("3) Return item");
                Console.WriteLine("4) My loans");
                Console.WriteLine("9) Log out");
                Console.Write("Choose: ");
                var c = Console.ReadLine();
                switch (c)
                {
                    case "1": ShowAvailable(); break;
                    case "2": LoanFlow(_currentUser!); break;
                    case "3": ReturnFlow(_currentUser!); break;
                    case "4": ShowMyLoans(_currentUser!); break;
                    case "9": _currentUser = null; return;
                    default: Pause("Invalid choice."); break;
                }
            }
        }

        private void EmployeeMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== Employee Menu ({_currentUser!.Name}, {_currentUser.UserID}) ===");
                Console.WriteLine("1) Browse available items");
                Console.WriteLine("2) Loan item");
                Console.WriteLine("3) Return item");
                Console.WriteLine("4) My loans");
                Console.WriteLine("5) Add new item");
                Console.WriteLine("6) Register new user");
                Console.WriteLine("7) Create loan for user");
                Console.WriteLine("9) Log out");
                Console.Write("Choose: ");
                var c = Console.ReadLine();
                switch (c)
                {
                    case "1": ShowAvailable(); break;
                    case "2": LoanFlow(_currentUser!); break;
                    case "3": ReturnFlow(_currentUser!); break;
                    case "4": ShowMyLoans(_currentUser!); break;
                    case "5": AddItemFlow((Employee)_currentUser!); break;
                    case "6": RegisterUserFlow((Employee)_currentUser!); break;
                    case "7": CreateLoanForUserFlow((Employee)_currentUser!); break;
                    case "9": _currentUser = null; return;
                    default: Pause("Invalid choice."); break;
                }
            }
        }

        private void ShowAvailable()
        {
            Console.Clear();
            Console.WriteLine("=== Available Items ===");
            var list = _library.ShowAvailableItems().ToList();
            if (!list.Any()) Console.WriteLine("(none)");
            else foreach (var i in list) Console.WriteLine(i.ShowInfo());
            Pause();
        }

        private void ShowMyLoans(User u)
        {
            Console.Clear();
            Console.WriteLine("=== My loans ===");
            var loans = _library.ShowMyLoans(u.UserID).ToList();
            if (!loans.Any()) Console.WriteLine("(none)");
            else
            {
                foreach (var l in loans)
                {
                    var daysLeft = (l.DueDate.Date - DateTime.Today).Days;
                    var status = l.IsOverdue() ? "OVERDUE" : $"{daysLeft} day(s) left";
                    Console.WriteLine($"[{l.LoanID}] {l.Item.Title} — Due: {l.DueDate:yyyy-MM-dd} ({status})");
                }
            }
            Pause();
        }

        private void LoanFlow(User u)
        {
            Console.Write("Enter ItemID: ");
            var id = Console.ReadLine() ?? "";
            Console.WriteLine(_library.CreateLoan(id, u.UserID, DateTime.Now));
            Pause();
        }

        private void ReturnFlow(User u)
        {
            Console.Write("Enter ItemID: ");
            var id = Console.ReadLine() ?? "";
            Console.WriteLine(_library.ReturnItem(id, u.UserID, DateTime.Now));
            Pause();
        }

        private void AddItemFlow(Employee actor)
        {
            Console.Write("Type (book/ebook/audiobook/periodical): ");
            var type = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
            Console.Write("Title: "); var title = Console.ReadLine() ?? "";
            Console.Write("Year: "); _ = int.TryParse(Console.ReadLine(), out var year);

            switch (type)
            {
                case "book":
                    Console.Write("Author: "); var ba = Console.ReadLine() ?? "";
                    Console.Write("Pages: "); _ = int.TryParse(Console.ReadLine(), out var pages);
                    Console.WriteLine(_library.AddLibraryItem(new Book(title, year, pages, ba), actor));
                    break;
                case "ebook":
                    Console.Write("Author: "); var ea = Console.ReadLine() ?? "";
                    Console.Write("File size MB: "); _ = double.TryParse(Console.ReadLine(), out var mb);
                    Console.WriteLine(_library.AddLibraryItem(new Ebook(title, year, mb, ea), actor));
                    break;
                case "audiobook":
                    Console.Write("Author: "); var aa = Console.ReadLine() ?? "";
                    Console.Write("Duration (hh:mm:ss): "); _ = TimeSpan.TryParse(Console.ReadLine(), out var dur);
                    Console.WriteLine(_library.AddLibraryItem(new Audiobook(title, year, dur, aa), actor));
                    break;
                case "periodical":
                    Console.Write("Issue number: "); _ = int.TryParse(Console.ReadLine(), out var issue);
                    Console.Write("Month: "); var month = Console.ReadLine() ?? "";
                    Console.WriteLine(_library.AddLibraryItem(new Periodical(title, year, issue, month), actor));
                    break;
                default:
                    Console.WriteLine("Unknown type.");
                    break;
            }
            Pause();
        }

        private void RegisterUserFlow(Employee actor)
        {
            Console.Write("Role (member/employee): ");
            var role = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
            Console.Write("Name: "); var name = Console.ReadLine() ?? "";
            Console.Write("Email: "); var email = Console.ReadLine() ?? "";

            User user = role == "employee" ? new Employee(name, email) : new Member(name, email);
            Console.WriteLine(_library.RegisterUser(user, actor));
            Pause();
        }

        private void CreateLoanForUserFlow(Employee actor)
        {
            Console.Write("UserID: "); var uid = Console.ReadLine() ?? "";
            Console.Write("ItemID: "); var iid = Console.ReadLine() ?? "";
            Console.WriteLine(_library.CreateLoan(iid, uid, DateTime.Now));
            Pause();
        }

        private static void Pause(string msg = "Press ENTER to continue...")
        {
            Console.WriteLine(msg);
            Console.ReadLine();
        }
    }
}