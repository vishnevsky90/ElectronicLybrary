namespace ElectronicLibrary.Models
{
    public class Book
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public int PublicationYear { get; set; }

        public string? Author { get; set; }
        public string? Genre { get; set; }

        public ICollection<BorrowedBook> BorrowedBooks { get; set; } = new List<BorrowedBook>();
    }
}