namespace ElectronicLibrary.Models
{
    public class BorrowedBook
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int BookId { get; set; }

        public DateTime BorrowedDate { get; set; } = DateTime.Now;
        public DateTime? ReturnDate { get; set; }

        public User User { get; set; } = null!;
        public Book Book { get; set; } = null!;
    }
}
