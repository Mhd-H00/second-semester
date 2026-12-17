namespace LibrarySystem.Domain.LibraryItems
{
    /// <summary>
    /// Represents a periodical (magazine or journal) in the library.
    /// </summary>
    public sealed class Periodical : LibraryItem
    {
        /// <summary>
        /// Gets the issue number of the periodical.
        /// </summary>
        public int IssueNumber { get; }
        
        /// <summary>
        /// Gets the month associated with this issue.
        /// </summary>
        public string Month { get; }

        /// <summary>
        /// Initializes a new instance of the Periodical class.
        /// </summary>
        /// <param name="title">The title of the periodical.</param>
        /// <param name="year">The publishing year.</param>
        /// <param name="issueNumber">The issue number.</param>
        /// <param name="month">The month of publication.</param>
        public Periodical(string title, int year, int issueNumber, string month)
            : base(title, year, loanPeriodDays: 3)
        {
            IssueNumber = issueNumber;
            Month = month;
        }

        /// <summary>
        /// Returns a formatted string with the periodical's information.
        /// </summary>
        /// <returns>A string containing the periodical's details including ID, title, issue number, and month.</returns>
        public override string ShowInfo() =>
            $"[{LibraryItemID}] Periodical: '{Title}' - Issue {IssueNumber}, {Month} {PublishingYear}";
    }
}