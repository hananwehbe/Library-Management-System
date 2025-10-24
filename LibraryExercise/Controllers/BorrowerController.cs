using LibraryExercise.Data;
using LibraryExercise.Models;
using LibraryExercise.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace LibraryExercise.Controllers
{
    public class BorrowerController : Controller
    {
        private readonly IBorrowerService _borrowerService;

        public BorrowerController(IBorrowerService borrowerService)
        {
            _borrowerService = borrowerService;
        }
        public async Task<IActionResult> Index()
        {
            var borrowers = await _borrowerService.GetAllBorrowersAsync();

            List<BorrowerViewModel> list = new List<BorrowerViewModel>();
            foreach (var b in borrowers)
            {
                list.Add(new BorrowerViewModel
                {
                    Id = b.Id,
                    Name = b.Name,
                    Email = b.Email,
                    BooksNames = b.Books.Select(book => book.Title).ToList(),
                });
            }

            return View(list);
        }
        [HttpGet]
        public async Task<IActionResult> AddBorrower()
        {
            var availableBooks = await _borrowerService.GetAllAvailableBooksAsync()     ;

            ViewData["BooksDropdown"] = new SelectList(availableBooks, "Id","Title");

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddBorrower(BorrowerViewModel model)
        {
            var existingEmail = await _borrowerService.IsEmailExistingAsync(model.Email);

            if (ModelState.IsValid)
            {
                if (existingEmail)
                {
                    ViewData["Message"] = "This email already exists";

                    var availableBooks = await _borrowerService.GetAllAvailableBooksAsync();
                    ViewData["BooksDropdown"] = new SelectList(availableBooks, "Id", "Title");

                    return View(model);
                }

                //var books = new List<Book>();
                //if(model.BooksIds != null)
                //{
                //        books = await _borrowerService.GetAllAvailableBooksAsync();  
                //        books= books.Where(d => model.BooksIds.Contains(d.Id) && d.IsAvailable).ToList();

                //        foreach(var book in books)
                //    {
                //        book.IsAvailable = false;
                //    }
                //}
                var books = await _borrowerService.GetSelectedBooksAsync(model.BooksIds);

                var borrower = new Borrower
                {
                    Name = model.Name,
                    Email = model.Email,
                    Books = books,
                };

                await _borrowerService.AddBorrowerAsync(borrower);

                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> EditBorrower(int id)
        {
            var borrower = await _borrowerService.GetBorrowerByIdAsync(id);

            var availableBooks = await _borrowerService.GetAllAvailableBooksAsync(); //for the dropdown

            if(borrower != null)
            {
                var seenBooks = availableBooks.Concat(borrower.Books); //available and already borrowed books

                ViewData["BooksDropdown"] = new SelectList(seenBooks, "Id", "Title");
            }
            
            var model = new BorrowerViewModel
            {
                Id = borrower.Id,
                Name = borrower.Name,
                Email = borrower.Email,
                BooksIds = borrower.Books.Select(b => b.Id).ToList(),
            };
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> EditBorrower(int id, BorrowerViewModel model)
        {
            if(!ModelState.IsValid)
            {
                var borrower = await _borrowerService.GetBorrowerByIdAsync(id);

                var availableBooks = await _borrowerService.GetAllAvailableBooksAsync();

                var seenBooks = availableBooks.Concat(borrower.Books); //available and already borrowed books

                ViewData["BooksDropdown"] = new SelectList(seenBooks, "Id", "Title");

                return View(model);
            }
           

            var selectedBooks = await _borrowerService.GetSelectedBooksAsync(model.BooksIds);

            var editedBorrower = new Borrower
            {
                Name = model.Name,
                Email = model.Email,
                Books = selectedBooks,
            };
                await _borrowerService.EditBorrowerAsync(id, editedBorrower);
                    
                return RedirectToAction("Index");
            

        }
        [HttpGet]
        public async Task<IActionResult> DeleteBorrower(int id)
        {
            var borrower = await _borrowerService.GetBorrowerByIdAsync(id);
            return View(borrower); 
        }
        [HttpPost, ActionName("DeleteBorrower")]
        public async Task<IActionResult> DeleteConfirmation(int id)
        {
            var borrower = await _borrowerService.GetBorrowerByIdAsync(id);

            if (borrower != null)
            {
                foreach(var b in borrower.Books)
                {
                    b.IsAvailable = true;
                }
                await _borrowerService.DeleteBorrowerAsync(borrower.Id);
            }
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> BorrowerDetails()
        {
            var borrower = await _borrowerService.GetAllBorrowersAsync();

            var showDetails = borrower.Select(b=>new DisplayBorrowerViewModel
            {
                Name = b.Name,
                Email= b.Email,
                Book= b.Books,
            }).ToList();

            return View(showDetails);
        }

    }
}
