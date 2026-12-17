using System;
using System.Collections.Generic;
using System.Linq;
using LibrarySystem.Domain.LibraryItems;
using LibrarySystem.Domain.Users;
using LibrarySystem.Domain.Loans;

namespace LibrarySystem.Application
{
        /// <summary>
        /// Core application service that manages all library operations including user registration,
        /// library item management, and loan transactions.
        /// </summary>
        public sealed class Library
        {
            /// <summary>
            /// Gets the collection of all library items (books, ebooks, audiobooks, periodicals).
            /// </summary>
            public IList<LibraryItem> ItemRegister { get; } = new List<LibraryItem>();
            
            /// <summary>
            /// Gets the collection of all registered users (members and employees).
            /// </summary>
            public IList<User> UserRegister { get; } = new List<User>();
            
            /// <summary>
            /// Gets the complete history of all loan transactions.
            /// </summary>
            public IList<Loan> LoanHistory { get; } = new List<Loan>();

        private const int MinYear = 1800;
        private const int MaxYear = 2026;

        private static bool ValidEmail(string email) => email.Contains('@');
        private static bool ValidYear(int year) => year >= MinYear && year <= MaxYear;
        private static bool IsEmployee(User actor) => actor is Employee;

        /// <summary>
        /// Registers a new user in the library system.
        /// </summary>
        /// <param name="newUser">The user to register (member or employee).</param>
        /// <param name="actor">The employee performing the registration.</param>
        /// <returns>A message indicating success or the reason for failure.</returns>
        public string RegisterUser(User newUser, User actor)
        {
            if (!IsEmployee(actor)) return "Denied: only employees can register users.";
            if (!ValidEmail(newUser.Email)) return "Invalid email (must contain '@').";

            // Assign sequential id depending on type
            if (newUser is Member) newUser.AssignUserId(IdGenerator.NextMemberId());
            else if (newUser is Employee) newUser.AssignUserId(IdGenerator.NextEmployeeId());
            else newUser.AssignUserId(IdGenerator.NextMemberId());

            UserRegister.Add(newUser);
            return $"User registered: {newUser.UserID} ({newUser.GetType().Name})";
        }

        /// <summary>
        /// Adds a new library item to the collection.
        /// </summary>
        /// <param name="item">The library item to add.</param>
        /// <param name="actor">The employee adding the item.</param>
        /// <returns>A message indicating success or the reason for failure.</returns>
        public string AddLibraryItem(LibraryItem item, User actor)
        {
            if (!IsEmployee(actor)) return "Denied: only employees can add items.";
            if (!ValidYear(item.PublishingYear)) return $"Invalid publishing year. Expected {MinYear}–{MaxYear}.";

            item.AssignId(IdGenerator.NextItemId());
            ItemRegister.Add(item);
            return $"Added: {item.LibraryItemID} — {item.Title}.";
        }

        /// <summary>
        /// Creates a new loan for a user to borrow an item.
        /// </summary>
        /// <param name="itemId">The ID of the item to borrow.</param>
        /// <param name="userId">The ID of the user borrowing the item.</param>
        /// <param name="now">The current date and time.</param>
        /// <returns>A message indicating success or the reason for failure.</returns>
        public string CreateLoan(string itemId, string userId, DateTime now)
        {
            var user = UserRegister.FirstOrDefault(u => u.UserID.Equals(userId, StringComparison.OrdinalIgnoreCase));
            var item = ItemRegister.FirstOrDefault(i => i.LibraryItemID.Equals(itemId, StringComparison.OrdinalIgnoreCase));

            if (user is null) return "User not found.";
            if (item is null) return "Item not found.";
            if (item.IsLoaned) return "Item is already loaned.";

            var activeLoans = LoanHistory.Count(l => l.User.UserID == user.UserID && l.ReturnDate is null);
            if (!user.CanBorrow(activeLoans)) return $"{user.GetType().Name} has reached the loan limit.";

            var loan = new Loan(IdGenerator.NextLoanId(), item, user, now);
            item.MarkLoaned();
            user.TrackBorrowed(item);
            LoanHistory.Add(loan);

            return $"Loan created: [{loan.LoanID}] '{item.Title}' — Due {loan.DueDate:yyyy-MM-dd}.";
        }

        /// <summary>
        /// Marks a borrowed item as returned.
        /// </summary>
        /// <param name="itemId">The ID of the item being returned.</param>
        /// <param name="userId">The ID of the user returning the item.</param>
        /// <param name="now">The current date and time.</param>
        /// <returns>A message indicating success or the reason for failure.</returns>
        public string ReturnItem(string itemId, string userId, DateTime now)
        {
            var loan = LoanHistory.FirstOrDefault(l =>
                l.Item.LibraryItemID.Equals(itemId, StringComparison.OrdinalIgnoreCase) &&
                l.User.UserID.Equals(userId, StringComparison.OrdinalIgnoreCase) &&
                l.ReturnDate is null);

            if (loan is null) return "Active loan not found for this user/item.";

            loan.MarkReturned(now);
            loan.Item.MarkReturned();
            loan.User.TrackReturned(loan.Item);

            return $"Returned: [{loan.LoanID}] '{loan.Item.Title}' — Returned on {now:yyyy-MM-dd}.";
        }

        /// <summary>
        /// Gets all library items that are currently available for borrowing.
        /// </summary>
        /// <returns>An enumerable collection of available library items.</returns>
        public IEnumerable<LibraryItem> ShowAvailableItems() => ItemRegister.Where(i => !i.IsLoaned);

        /// <summary>
        /// Gets all currently active loans for a specific user.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>An enumerable collection of the user's active loans.</returns>
        public IEnumerable<Loan> ShowMyLoans(string userId) =>
            LoanHistory.Where(l => l.User.UserID.Equals(userId, StringComparison.OrdinalIgnoreCase) && l.ReturnDate is null);
    }
}