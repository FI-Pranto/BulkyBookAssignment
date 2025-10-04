using BulkyBook.Models;
using BulkyBook.Repositories;

namespace BulkyBook.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }
        public void AddBook(Book book)
        {
            _bookRepository.Add(book);
        }

        public List<Book> GetAllBooks()
        {
            return _bookRepository.GetAll();
        }

        public Book? GetBookById(int? id)
        {
            return _bookRepository.Get(b => b.Id == id);
        }

        public void RemoveBook(Book book)
        {
            _bookRepository.Remove(book);
        }

        public void UpdateBook(Book book)
        {
            _bookRepository.Update(book);
        }
    }
}
