using System;

namespace LibrarySystem.Domain.Loans
{
        /// <summary>
        /// Represents a loan transaction for a library item borrowed by a user.
        /// </summary>
        public sealed class Loan
        {
            /// <summary>
            /// Gets the unique loan identifier (e.g., L001).
            /// </summary>
            public string LoanID { get; internal set; } = string.Empty;
            
            /// <summary>
            /// Gets the library item being loaned.
            /// </summary>
            public LibrarySystem.Domain.LibraryItems.LibraryItem Item { get; }
            
            /// <summary>
            /// Gets the user who borrowed the item.
            /// </summary>
            public LibrarySystem.Domain.Users.User User { get; }
            
            /// <summary>
            /// Gets the date the item was borrowed.
            /// </summary>
            public DateTime LoanDate { get; }
            
            /// <summary>
            /// Gets the due date for returning the item.
            /// </summary>
            public DateTime DueDate { get; }
            
            /// <summary>
            /// Gets the date the item was returned, or null if still on loan.
            /// </summary>
            public DateTime? ReturnDate { get; private set; }

            /// <summary>
            /// Initializes a new instance of the Loan class.
        /// </summary>
        /// <param name="loanId">The unique loan identifier.</param>
        /// <param name="item">The library item being loaned.</param>
        /// <param name="user">The user borrowing the item.</param>
        /// <param name="loanDate">The date the item was borrowed.</param>
        public Loan(string loanId, LibrarySystem.Domain.LibraryItems.LibraryItem item, LibrarySystem.Domain.Users.User user, DateTime loanDate)
        {
            LoanID = loanId;
            Item = item;
            User = user;
            LoanDate = loanDate;
            DueDate = loanDate.AddDays(item.LoanPeriodDays);
        }

        /// <summary>
        /// Marks the item as returned on the specified date.
        /// </summary>
        /// <param name="when">The date the item was returned.</param>
        public void MarkReturned(DateTime when)
        {
            ReturnDate = when;
        }

        /// <summary>
        /// Determines whether the loan is overdue.
        /// </summary>
        /// <param name="asOf">The date to check against (defaults to today if not specified).</param>
        /// <returns>True if the item is overdue and not yet returned; otherwise, false.</returns>
        public bool IsOverdue(DateTime? asOf = null)
        {
            var d = (asOf ?? DateTime.Today).Date;
            return ReturnDate is null && d > DueDate.Date;
        }
    }
}