using System;

namespace LibrarySystem.Domain.LibraryItems
{
    /// <summary>
    /// Represents an audiobook in the library.
    /// </summary>
    public sealed class Audiobook : LibraryItem
    {
        /// <summary>
        /// Gets the author of the audiobook.
        /// </summary>
        public string Author { get; }
        
        /// <summary>
        /// Gets the total duration of the audiobook.
        /// </summary>
        public TimeSpan Duration { get; }

        /// <summary>
        /// Initializes a new instance of the Audiobook class.
        /// </summary>
        /// <param name="title">The title of the audiobook.</param>
        /// <param name="year">The publishing year.</param>
        /// <param name="duration">The total duration of the audiobook.</param>
        /// <param name="author">The author's name.</param>
        public Audiobook(string title, int year, TimeSpan duration, string author)
            : base(title, year, loanPeriodDays: 7)
        {
            Duration = duration;
            Author = author;
        }

        /// <summary>
        /// Returns a formatted string with the audiobook's information.
        /// </summary>
        /// <returns>A string containing the audiobook's details including ID, title, author, and duration.</returns>
        public override string ShowInfo() =>
            $"[{LibraryItemID}] Audiobook: '{Title}' by {Author} - {Duration:g}";
    }
}