using System.Collections.Generic;

namespace LibrarySystem.Domain.Users
{
        /// <summary>
        /// Abstract base class representing a library user (member or employee).
        /// </summary>
        public abstract class User
        {
            /// <summary>
            /// Gets the unique user identifier (e.g., M001 or E001).
            /// </summary>
            public string UserID { get; internal set; } = string.Empty;
            
            /// <summary>
            /// Gets the user's full name.
            /// </summary>
            public string Name { get; }
            
            /// <summary>
            /// Gets the user's email address.
            /// </summary>
            public string Email { get; }
            
            /// <summary>
            /// Gets the user's password for authentication.
            /// </summary>
            public string Password { get; }

        protected readonly List<LibrarySystem.Domain.LibraryItems.LibraryItem> _borrowed = new();

        protected User(string name, string email, string password = "1234")
        {
            Name = name;
            Email = email;
            Password = password;
        }

        internal void AssignUserId(string id) => UserID = id;
        internal void TrackBorrowed(LibrarySystem.Domain.LibraryItems.LibraryItem item) => _borrowed.Add(item);
        internal void TrackReturned(LibrarySystem.Domain.LibraryItems.LibraryItem item) => _borrowed.Remove(item);

        /// <summary>
        /// Gets a read-only collection of library items currently borrowed by this user.
        /// </summary>
        public IReadOnlyCollection<LibrarySystem.Domain.LibraryItems.LibraryItem> Borrowed => _borrowed.AsReadOnly();

        /// <summary>
        /// Determines whether this user can borrow more items based on their current active loans.
        /// </summary>
        /// <param name="currentActiveLoans">The number of currently active loans for this user.</param>
        /// <returns>True if the user can borrow an item; otherwise, false.</returns>
        public abstract bool CanBorrow(int currentActiveLoans);
    }
}