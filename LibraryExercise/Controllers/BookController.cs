using LibraryExercise.Models;
using LibraryExercise.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace LibrarySystem.Controllers
{
    [Route("[controller]/[action]")]
    public class BookController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IAuthorService _authorService;
        public BookController(IBookService bookService, IAuthorService authorService)
        {
            _bookService = bookService;
            _authorService = authorService;
        }
        public async Task<IActionResult> Index()
        {
            var books = await _bookService.GetAllBooksAsync();

            List<BookViewModel> list = new List<BookViewModel>();
            foreach (var book in books)
            {
                list.Add(new BookViewModel
                {
                    Id = book.Id,
                    Title = book.Title,
                    Year = book.Year,
                    IsAvailable = book.IsAvailable,
                    AuthorName = book.Author?.Name,
                });
            }
            return View(list);
        }
        [HttpGet]
        public async Task<IActionResult> AddBook()
        {
            var authors = await _authorService.GetAllAuthorsAsync();

            ViewBag.AuthorsDropdown = authors
                .Select( a => new SelectListItem
                {
                    Value = a.Id.ToString(),
                    Text = $"{a.Name}"
                }).ToList();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddBook(BookViewModel model)
        {

            if (ModelState.IsValid)
            {
                var book = new Book
                {
                    Title = model.Title,
                    Year = model.Year,
                    IsAvailable = model.IsAvailable,
                    AuthorId = model.AuthorId,

                };
                await _bookService.AddBookAsync(book);

                return RedirectToAction("Index");
            }
            var authors = await _authorService.GetAllAuthorsAsync();

            ViewBag.AuthorsDropdown = authors
                .Select(a => new SelectListItem
                {
                    Value = a.Id.ToString(),
                    Text = $"{a.Name}"
                }).ToList();

            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> EditBook(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);

            var authors = await _authorService.GetAllAuthorsAsync();

            ViewBag.AuthorsDropdown = authors
                .Select(a => new SelectListItem
                {
                    Value = a.Id.ToString(),
                    Text = $"{a.Name}",
                }).ToList();

            var model = new BookViewModel
            {
                Id = book.Id,
                Title = book.Title,
                Year = book.Year,
                IsAvailable = book.IsAvailable,
                AuthorId = book.AuthorId,
            };
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> EditBook(int id, BookViewModel model)
        {

            if (ModelState.IsValid)
            {
                var book = await _bookService.GetBookByIdAsync(id);

                if (book == null)
                    return NotFound();

                book.Title = model.Title;
                book.Year = model.Year;

                if (model.IsAvailable)
                {
                    book.IsAvailable = true;
                    book.BorrowerId = null;
                }
                book.AuthorId = model.AuthorId;


                await _bookService.EditBookAsync(id, book);
            }

            var authors = await _authorService.GetAllAuthorsAsync();

            ViewBag.AuthorsDropdown = authors
                .Select(a => new SelectListItem
                {
                    Value = a.Id.ToString(),
                    Text = $"{a.Name}",
                }).ToList();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            return View(book);
        }
        [HttpPost, ActionName("DeleteBook")]
        public async Task<IActionResult> DeleteConfirmation(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book != null)
            {
                await _bookService.DeleteBookAsync(book.Id);
            }
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> BookDetails()
        {
            var book = await _bookService.GetAllBooksAsync();

            var showBook = book.Select(b => new BookViewModel
            {
                Id = b.Id,
                Title = b.Title,
                IsAvailable = b.IsAvailable,
                Year = b.Year,
                Borrower = b.Borrower,
            }).ToList();

            return View(showBook);
        }
       


    }
}
