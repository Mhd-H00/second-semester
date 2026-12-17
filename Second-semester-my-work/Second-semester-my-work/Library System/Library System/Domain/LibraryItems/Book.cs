namespace LibrarySystem.Domain.LibraryItems
{
    /// <summary>
    /// Represents a physical book in the library.
    /// </summary>
    public sealed class Book : LibraryItem
    {
        /// <summary>
        /// Gets the author of the book.
        /// </summary>
        public string Author { get; }
        
        /// <summary>
        /// Gets the number of pages in the book.
        /// </summary>
        public int Pages { get; }

        /// <summary>
        /// Initializes a new instance of the Book class.
        /// </summary>
        /// <param name="title">The title of the book.</param>
        /// <param name="year">The publishing year.</param>
        /// <param name="pages">The number of pages.</param>
        /// <param name="author">The author's name.</param>
        public Book(string title, int year, int pages, string author)
            : base(title, year, loanPeriodDays: 14)
        {
            Pages = pages;
            Author = author;
        }

        /// <summary>
        /// Returns a formatted string with the book's information.
        /// </summary>
        /// <returns>A string containing the book's details including ID, title, author, year, and page count.</returns>
        public override string ShowInfo() =>
            $"[{LibraryItemID}] Book: '{Title}' by {Author} ({PublishingYear}) - {Pages} pages";
    }
}