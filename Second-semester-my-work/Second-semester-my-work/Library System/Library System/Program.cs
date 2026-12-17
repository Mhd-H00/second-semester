using System;
using LibrarySystem.Application;
using LibrarySystem.Domain.LibraryItems;
using LibrarySystem.Domain.Users;

namespace LibrarySystem
{
    public static class Program
    {
        public static void Main()
        {
            var library = new Library();

            // Seed 10 employees (E001..E010)
            for (int i = 1; i <= 10; i++)
            {
                var e = new Employee($"Employee{i}", $"employee{i}@example.com");
                // assign and add via a special bootstrapping employee (self-register)
                // we need an initial employee to register others - create one temporary
                if (i == 1)
                {
                    // create initial employee directly and assign id for bootstrapping
                    e.AssignUserId(IdGenerator.NextEmployeeId());
                    library.UserRegister.Add(e);
                }
                else
                {
                    // register using first employee
                    library.RegisterUser(new Employee($"Employee{i}", $"employee{i}@example.com"), library.UserRegister[0]);
                }
            }

            // Seed 10 members (M001..M010) registered by first employee
            for (int i = 1; i <= 10; i++)
            {
                var m = new Member($"Member{i}", $"member{i}@example.com");
                library.RegisterUser(m, library.UserRegister[0]);
            }

            // Seed 10 of each LibraryItem type
            for (int i = 1; i <= 10; i++)
            {
                library.AddLibraryItem(new Book($"Book Title {i}", 2000 + (i % 20), 100 + i, $"Author {i}"), library.UserRegister[0]);
            }
            for (int i = 1; i <= 10; i++)
            {
                library.AddLibraryItem(new Audiobook($"Audiobook Title {i}", 2005 + (i % 15), TimeSpan.FromMinutes(30 + i * 10), $"Author A{i}"), library.UserRegister[0]);
            }
            for (int i = 1; i <= 10; i++)
            {
                library.AddLibraryItem(new Ebook($"Ebook Title {i}", 2010 + (i % 10), 1.5 + i * 0.5, $"Author E{i}"), library.UserRegister[0]);
            }
            for (int i = 1; i <= 10; i++)
            {
                library.AddLibraryItem(new Periodical($"Periodical {i}", 2020 + (i % 6), i, "March"), library.UserRegister[0]);
            }

            // Run menu
            new LibrarySystem.UI.ConsoleApp.Menu(library).Run();
        }
    }
}