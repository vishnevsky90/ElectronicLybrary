using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ElectronicLibrary.Data;
using ElectronicLibrary.Models;
using ElectronicLibrary.Repositories;

class Program
{
    static void Main(string[] args)
    {
        var services = new ServiceCollection();

        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        services.AddDbContext<LibraryContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<UserRepository>();
        services.AddScoped<BookRepository>();

        var serviceProvider = services.BuildServiceProvider();

        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<LibraryContext>();
        var userRepository = scope.ServiceProvider.GetRequiredService<UserRepository>();
        var bookRepository = scope.ServiceProvider.GetRequiredService<BookRepository>();

        // Создание БД
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        // Добавление тестовых данных
        var user = new User { Name = "Иван Петров", Email = "ivan@example.com" };
        userRepository.Add(user);

        var book = new Book
        {
            Title = "Война и мир",
            PublicationYear = 1869,
            Author = "Лев Толстой",
            Genre = "Роман"
        };
        bookRepository.Add(book);

        Console.WriteLine($"  Получение пользователя по ID: {userRepository.GetById(1)?.Name}");
        Console.WriteLine($"  Получение книги по ID: {bookRepository.GetById(1)?.Title}");
        Console.WriteLine($"  Все пользователи: {userRepository.GetAll().Count()}");
        Console.WriteLine($"  Все книги: {bookRepository.GetAll().Count()}");

        userRepository.UpdateUserName(1, "Иван Петрович Иванов");
        bookRepository.UpdatePublicationYear(1, 1868);
        Console.WriteLine($"  Новое имя: {userRepository.GetById(1)?.Name}");
        Console.WriteLine($"  Новый год: {bookRepository.GetById(1)?.PublicationYear}");

        Console.WriteLine("\nДополнительные методы из финальной части:");
        Console.WriteLine($"  Книг автора 'Лев Толстой': {bookRepository.GetBooksCountByAuthor("Лев Толстой")}");
        Console.WriteLine($"  Книг жанра 'Роман': {bookRepository.GetBooksCountByGenre("Роман")}");
        Console.WriteLine($"  Существует ли книга 'Война и мир' Толстого: {bookRepository.IsBookExists("Лев Толстой", "Война и мир")}");

        var latestBook = bookRepository.GetLatestPublishedBook();
        Console.WriteLine($"  Последняя книга: {latestBook?.Title} ({latestBook?.PublicationYear})");

        Console.WriteLine($"  Книг на руках у пользователя: {userRepository.GetUserBorrowedBooksCount(1)}");

        // Выдача книги на руки
        var borrowRecord = new BorrowedBook
        {
            UserId = 1,
            BookId = 1,
            BorrowedDate = DateTime.Now
        };
        context.BorrowedBooks.Add(borrowRecord);
        context.SaveChanges();
    }
}