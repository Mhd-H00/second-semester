namespace LibrarySystem.Domain.Users
{
        /// <summary>
        /// Represents an employee of the library who can manage library items and register users.
        /// Employees have a higher loan limit (10 items) compared to members.
        /// </summary>
        public sealed class Employee : User
        {
            private const int MaxLoans = 10;

            /// <summary>
            /// Initializes a new instance of the Employee class.
            /// </summary>
            /// <param name="name">The employee's full name.</param>
            /// <param name="email">The employee's email address.</param>
            /// <param name="password">The employee's password (default is "1234").</param>
            public Employee(string name, string email, string password = "1234") : base(name, email, password) { }

        /// <summary>
        /// Determines whether the employee can borrow more items.
        /// </summary>
        /// <param name="currentActiveLoans">The number of currently active loans.</param>
        /// <returns>True if the employee has fewer than 10 active loans; otherwise, false.</returns>
        public override bool CanBorrow(int currentActiveLoans) => currentActiveLoans < MaxLoans;
    }
}