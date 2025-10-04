using BulkyBook.Models;

namespace BulkyBook.Services
{
    public interface IBookService
    {
        void AddBook(Book book);

        void RemoveBook(Book book);

        void UpdateBook(Book book);

        Book? GetBookById(int? id);

        List<Book> GetAllBooks();
    }
}
