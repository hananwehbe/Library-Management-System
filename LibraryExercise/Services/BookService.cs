using LibraryExercise.Data;
using LibraryExercise.Models;
using LibraryExercise.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryExercise.Services
{
    public class BookService : IBookService
    {
        private readonly LibraryContext _context;

        public BookService(LibraryContext context)
        {
            _context = context;
        }

        //first function 
        public async Task<List<Book>> GetAllBooksAsync()
        {
            return await _context.Books
                .Include(x=>x.Borrower)
                .Include(a => a.Author)
                .ToListAsync();
        }
        //second function
        public async Task<Book> GetBookByIdAsync(int id)
        {var book = await _context.Books
                .Include(b => b.Borrower)
                .Include(a => a.Author)
                .FirstOrDefaultAsync(x => x.Id == id);

            return book;
        }
        //third function
        public async Task<Book> AddBookAsync(Book newBook)
        {
            _context.Books.Add(newBook);
            await _context.SaveChangesAsync();
            return newBook;
        }
        //fourth function
        public async Task<bool> EditBookAsync(int id, Book editedBook)
        {
            var book = await _context.Books
                .Include(b => b.Borrower)
                .Include(a => a.Author)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (book == null)
                return false;

            book.Title = editedBook.Title;
            book.Year = editedBook.Year;
            book.IsAvailable = editedBook.IsAvailable;
            book.Borrower = editedBook.Borrower;
            book.Author = editedBook.Author;

            await _context.SaveChangesAsync();
            return true;
        }
        //fifth function
        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = await _context.Books
                .Include(b => b.Borrower)
                .Include(a => a.Author)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (book == null) 
                return false;

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return true;

        }
    }
}
