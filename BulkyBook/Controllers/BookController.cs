using BulkyBook.Models;
using BulkyBook.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BulkyBook.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        public IActionResult Index()
        {
            try
            {
                var books = _bookService.GetAllBooks();
                return View(books);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to load books. Please try again.";
                Console.WriteLine(ex);
                return View(new List<Book>());
            }
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public IActionResult Create(Book book)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _bookService.AddBook(book);
                    TempData["SuccessMessage"] = "Book added successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException dbEx)
                {
                    TempData["ErrorMessage"] = "Database error while adding the book.";
                    Console.WriteLine(dbEx);
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Unexpected error occurred while adding the book.";
                    Console.WriteLine(ex);
                }
            }
            return View(book);
        }

        public IActionResult Edit(int? id)
        {
            try
            {
                var book = _bookService.GetBookById(id);
                if (book == null)
                {
                    TempData["ErrorMessage"] = "Book not found.";
                    return NotFound();
                }
                return View(book);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading book for editing.";
                Console.WriteLine(ex);
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public IActionResult Edit(Book book)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _bookService.UpdateBook(book);
                    TempData["SuccessMessage"] = "Book updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException dbEx)
                {
                    TempData["ErrorMessage"] = "Database error while updating the book.";
                    Console.WriteLine(dbEx);
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Unexpected error occurred while updating the book.";
                    Console.WriteLine(ex);
                }
            }
            return View(book);
        }

        public IActionResult Delete(int? id)
        {
            try
            {
                var book = _bookService.GetBookById(id);
                if (book == null)
                {
                    TempData["ErrorMessage"] = "Book not found.";
                    return NotFound();
                }
                return View(book);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading book for deletion.";
                Console.WriteLine(ex);
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public IActionResult Delete(Book book)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _bookService.RemoveBook(book);
                    TempData["SuccessMessage"] = "Book deleted successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException dbEx)
                {
                    TempData["ErrorMessage"] = "Database error while deleting the book.";
                    Console.WriteLine(dbEx);
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Unexpected error occurred while deleting the book.";
                    Console.WriteLine(ex);
                }
            }
            return View(book);
        }

        public IActionResult Details(int? id)
        {
            try
            {
                var book = _bookService.GetBookById(id);
                if (book == null)
                {
                    TempData["ErrorMessage"] = "Book not found.";
                    return NotFound();
                }
                return View(book);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading book details.";
                Console.WriteLine(ex);
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
