using LibraryExercise.Data;
using LibraryExercise.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace LibraryExercise.Controllers
{
    public class DashboardController : Controller
    {
        private readonly LibraryContext _context;

        public DashboardController(LibraryContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            int totalBooks = await _context.Books.CountAsync();
            int borrowedBooks = await _context.Books.CountAsync(x=>x.BorrowerId != null);
            int availableBooks = totalBooks - borrowedBooks;
            int totalBorrowers = await _context.Borrowers.CountAsync();

            var model = new DashboardViewModel
            {
                TotalBooks = totalBooks,
                BorrowedBooks = borrowedBooks,
                AvailableBooks = availableBooks,
                TotalBorrowers = totalBorrowers,
            };
            return View(model);
        }
    }
}
