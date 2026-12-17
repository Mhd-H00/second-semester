namespace LibrarySystem.Domain.Users
{
        /// <summary>
        /// Represents a library member who can borrow library items.
        /// Members have a lower loan limit (5 items) compared to employees.
        /// </summary>
        public sealed class Member : User
        {
            private const int MaxLoans = 5;

            /// <summary>
            /// Initializes a new instance of the Member class.
            /// </summary>
            /// <param name="name">The member's full name.</param>
            /// <param name="email">The member's email address.</param>
            /// <param name="password">The member's password (default is "1234").</param>
            public Member(string name, string email, string password = "1234") : base(name, email, password) { }

        /// <summary>
        /// Determines whether the member can borrow more items.
        /// </summary>
        /// <param name="currentActiveLoans">The number of currently active loans.</param>
        /// <returns>True if the member has fewer than 5 active loans; otherwise, false.</returns>
        public override bool CanBorrow(int currentActiveLoans) => currentActiveLoans < MaxLoans;
    }
}