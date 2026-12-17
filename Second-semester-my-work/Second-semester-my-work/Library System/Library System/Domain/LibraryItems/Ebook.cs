namespace LibrarySystem.Domain.LibraryItems
{
    /// <summary>
    /// Represents an electronic book (e-book) in the library.
    /// </summary>
    public sealed class Ebook : LibraryItem
    {
        /// <summary>
        /// Gets the author of the e-book.
        /// </summary>
        public string Author { get; }
        
        /// <summary>
        /// Gets the file size of the e-book in megabytes.
        /// </summary>
        public double FileSizeMb { get; }

        /// <summary>
        /// Initializes a new instance of the Ebook class.
        /// </summary>
        /// <param name="title">The title of the e-book.</param>
        /// <param name="year">The publishing year.</param>
        /// <param name="fileSizeMb">The file size in megabytes.</param>
        /// <param name="author">The author's name.</param>
        public Ebook(string title, int year, double fileSizeMb, string author)
            : base(title, year, loanPeriodDays: 21)
        {
            FileSizeMb = fileSizeMb;
            Author = author;
        }

        /// <summary>
        /// Returns a formatted string with the e-book's information.
        /// </summary>
        /// <returns>A string containing the e-book's details including ID, title, author, and file size.</returns>
        public override string ShowInfo() =>
            $"[{LibraryItemID}] E-book: '{Title}' by {Author} - {FileSizeMb:0.##} MB";
    }
}