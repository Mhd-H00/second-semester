namespace LibrarySystem.Domain.LibraryItems
{
        /// <summary>
        /// Abstract base class representing a library item that can be loaned out.
        /// </summary>
        public abstract class LibraryItem
        {
            /// <summary>
            /// Gets the unique library item identifier (e.g., ITM001).
            /// </summary>
            public string LibraryItemID { get; internal set; } = string.Empty;
            
            /// <summary>
            /// Gets the title of the library item.
            /// </summary>
            public string Title { get; }
            
            /// <summary>
            /// Gets the publishing year of the library item.
            /// </summary>
            public int PublishingYear { get; }
            
            /// <summary>
            /// Gets a value indicating whether the item is currently on loan.
            /// </summary>
            public bool IsLoaned { get; private set; }
            
            /// <summary>
            /// Gets the number of days this item can be loaned.
            /// </summary>
            public int LoanPeriodDays { get; }

        protected LibraryItem(string title, int publishingYear, int loanPeriodDays)
        {
            Title = title;
            PublishingYear = publishingYear;
            LoanPeriodDays = loanPeriodDays;
        }

        internal void AssignId(string id) => LibraryItemID = id;
        internal void MarkLoaned() => IsLoaned = true;
        internal void MarkReturned() => IsLoaned = false;

        /// <summary>
        /// Returns a formatted string with the item's information.
        /// </summary>
        /// <returns>A string containing the item's details.</returns>
        public abstract string ShowInfo();
    }
}