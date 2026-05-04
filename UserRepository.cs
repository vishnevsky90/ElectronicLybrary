using ElectronicLibrary.Models;
using ElectronicLibrary.Data;

namespace ElectronicLibrary.Repositories
{
    public class UserRepository
    {
        private readonly LibraryContext _context;

        public UserRepository(LibraryContext context)
        {
            _context = context;
        }

        // Выбор объекта по ID 
        public User? GetById(int id)
        {
            return _context.Users.FirstOrDefault(u => u.Id == id);
        }

        // Выбор всех объектов
        public IEnumerable<User> GetAll()
        {
            return _context.Users.ToList();
        }

        // Добавление объекта
        public void Add(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        // Удаление объекта
        public void Delete(User user)
        {
            _context.Users.Remove(user);
            _context.SaveChanges();
        }

        // Обновление имени пользователя (по Id)
        public bool UpdateUserName(int userId, string newName)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return false;

            user.Name = newName;
            _context.SaveChanges();
            return true;
        }

        // Есть ли книга на руках у пользователя
        public bool IsBookBorrowedByUser(int userId, int bookId)
        {
            return _context.BorrowedBooks
                .Any(bb => bb.UserId == userId
                        && bb.BookId == bookId
                        && bb.ReturnDate == null);
        }

        // Количество книг на руках у пользователя
        public int GetUserBorrowedBooksCount(int userId)
        {
            return _context.BorrowedBooks
                .Count(bb => bb.UserId == userId && bb.ReturnDate == null);
        }
    }
}