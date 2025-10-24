using LibraryExercise.Data;
using LibraryExercise.Models;
using LibraryExercise.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryExercise.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookAPIController : ControllerBase
    {
        private readonly IBookService _bookService;
        public BookAPIController(IBookService bookService)
        {
            _bookService = bookService;
        }

        #region return all books
        [HttpGet]
        public async Task<IActionResult> GetBooks()
        {
            var books = await _bookService.GetAllBooksAsync();
            return Ok(books);
        }
        #endregion

        #region return a specific book
        [HttpGet("{id}")]
        public async Task<ActionResult> GetBookById(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);

            if (book == null)
                return NotFound();

            return Ok(book);
        }
        #endregion

        #region Add a new book
        [HttpPost]
        public async Task<ActionResult> AddBook(Book newBook)
        {
            if(newBook == null)
                return BadRequest();

            var addedBook = await _bookService.AddBookAsync(newBook);

            
            return CreatedAtAction(nameof(AddBook),new {id = addedBook.Id}, addedBook);
        }
        #endregion

        #region Edit book
        [HttpPut("{id}")]
        public async Task<ActionResult> EditBook(int id,Book editedBook)
        {
            var book = await _bookService.EditBookAsync(id,editedBook);

            if (book == null)
                return NotFound();

            return NoContent();
        }
        #endregion

        #region delete a book
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBook(int id)
        {
            var book = await _bookService.DeleteBookAsync(id);

            if (book == null)
                return NotFound();

            return NoContent();
        }
        #endregion

    }
}
