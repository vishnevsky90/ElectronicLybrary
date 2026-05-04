using ElectronicLibrary.Models;
using ElectronicLibrary.Data;

namespace ElectronicLibrary.Repositories
{
    public class BookRepository
    {
        private readonly LibraryContext _context;

        public BookRepository(LibraryContext context)
        {
            _context = context;
        }

        // Выбор объекта по ID
        public Book? GetById(int id)
        {
            return _context.Books.FirstOrDefault(b => b.Id == id);
        }

        // Выбор всех объектов
        public IEnumerable<Book> GetAll()
        {
            return _context.Books.ToList();
        }

        // Добавление объекта
        public void Add(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
        }

        // Удаление объекта
        public void Delete(Book book)
        {
            _context.Books.Remove(book);
            _context.SaveChanges();
        }

        // Обновление года выпуска книги (по Id)
        public bool UpdatePublicationYear(int bookId, int newYear)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == bookId);
            if (book == null) return false;

            book.PublicationYear = newYear;
            _context.SaveChanges();
            return true;
        }

        // Список книг определенного жанра между годами
        public IEnumerable<Book> GetBooksByGenreAndYearRange(string genre, int startYear, int endYear)
        {
            return _context.Books
                .Where(b => b.Genre == genre
                         && b.PublicationYear >= startYear
                         && b.PublicationYear <= endYear)
                .ToList();
        }

        // Количество книг определенного автора
        public int GetBooksCountByAuthor(string author)
        {
            return _context.Books.Count(b => b.Author == author);
        }

        // Количество книг определенного жанра
        public int GetBooksCountByGenre(string genre)
        {
            return _context.Books.Count(b => b.Genre == genre);
        }

        // Есть ли книга автора с названием
        public bool IsBookExists(string author, string title)
        {
            return _context.Books.Any(b => b.Author == author && b.Title == title);
        }

        // Последняя вышедшая книга
        public Book? GetLatestPublishedBook()
        {
            return _context.Books
                .OrderByDescending(b => b.PublicationYear)
                .FirstOrDefault();
        }

        // Список книг по алфавиту
        public IEnumerable<Book> GetAllBooksSortedByTitle()
        {
            return _context.Books.OrderBy(b => b.Title).ToList();
        }

        // Список книг по убыванию года
        public IEnumerable<Book> GetAllBooksSortedByYearDescending()
        {
            return _context.Books.OrderByDescending(b => b.PublicationYear).ToList();
        }
    }
}