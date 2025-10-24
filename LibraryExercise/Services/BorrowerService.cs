using LibraryExercise.Data;
using LibraryExercise.Models;
using LibraryExercise.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using static System.Reflection.Metadata.BlobBuilder;

namespace LibraryExercise.Services
{
    public class BorrowerService : IBorrowerService
    {
        private readonly LibraryContext _context;

        public BorrowerService(LibraryContext context)
        {
            _context = context;
        }
        //first function
        public async Task<List<Borrower>> GetAllBorrowersAsync()
        {
            var borrower = await _context.Borrowers.Include(x=>x.Books).ToListAsync();
            return borrower;
        }
        //available books
        public async Task<List<Book>> GetAllAvailableBooksAsync()
        {
            var books = await _context.Books.Where(b => b.IsAvailable).ToListAsync();

            return books;
        }
       public async Task<bool> IsEmailExistingAsync(string email)
        {
            var borrowerEmail= await _context.Borrowers.FirstOrDefaultAsync(b=>b.Email==email);
            if (borrowerEmail == null)
                return false;
            return true;
        }
        public async Task<List<Book>> GetSelectedBooksAsync(List<int> bookIds)
        {
            var selectedBooks = await _context.Books
                .Where(b => bookIds.Contains(b.Id) && b.IsAvailable)
                .ToListAsync();

            foreach(var book in selectedBooks)
            {
                book.IsAvailable = false;
            }

            return selectedBooks;
        }
        //second function
        public async Task<Borrower> GetBorrowerByIdAsync(int id)
        {
            var borrower = await _context.Borrowers
                .Include(x => x.Books).FirstOrDefaultAsync(x=>x.Id==id);

            return borrower;
        }
        //third function
        public async Task<Borrower> AddBorrowerAsync(Borrower newBorrower)
        {
            _context.Borrowers.Add(newBorrower);
            await _context.SaveChangesAsync();
            return newBorrower;
        }

        //fourth function
        public async Task<bool> EditBorrowerAsync(int id, Borrower editedBorrower)
        {
            var borrower = await _context.Borrowers.Include(x=>x.Books)
                .FirstOrDefaultAsync(x=>x.Id==id);

            if (borrower == null)
                return false;

            borrower.Name = editedBorrower.Name;
            borrower.Email = editedBorrower.Email;

            foreach(var oldBook in borrower.Books)
            {
                oldBook.IsAvailable = true;
            }

            borrower.Books.Clear();

            foreach(var book in editedBorrower.Books)
            {
                borrower.Books.Add(book);
                book.IsAvailable = false;
            }

            await _context.SaveChangesAsync();
            return true;
        }
        //fifth function
        public async Task<bool> DeleteBorrowerAsync(int id)
        {
            var borrower = await _context.Borrowers.Include(x => x.Books)
               .FirstOrDefaultAsync(x => x.Id == id);

            if (borrower == null)
                return false;

            _context.Borrowers.Remove(borrower);
            await _context.SaveChangesAsync();

            return true;
        
        }

        //sixth function
        public async Task<bool> AssignBookAsync(int bookId, int borrowId)
        {
            var book = await _context.Books.FindAsync(bookId);
            if(book== null)
                return false;

            var borrower = await _context.Borrowers.FindAsync(borrowId);
            if(borrower== null)
                return false;

            if (!book.IsAvailable)
                return false;

            book.BorrowerId = borrower.Id;
            book.IsAvailable = false;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
