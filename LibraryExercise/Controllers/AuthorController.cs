using LibraryExercise.Models;
using LibraryExercise.Models.Constants;
using LibraryExercise.Services;
using LibraryExercise.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryExercise.Controllers
{
    public class AuthorController : Controller
    {
        private readonly IAuthorService _authorService;
        public AuthorController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        public async Task<IActionResult> Index(string search, int pageNumber = PagingConstants.PageNumber)
        {
            int pageSize = PagingConstants.PageSize; 

            //get the query 
            var query =  _authorService.GetAllAuthorsQuery(search);

            //fetch paginated results
            var pagedAuthors = await PaginationList<Author>.CreateAsync(query, pageNumber, pageSize);

            //map only current page items
            var authorsList = pagedAuthors.Items.Select(a => new AuthorViewModel
            {
                Id = a.Id,
                Name = a.Name,
                Biography = a.Biography,
                Books = a.Books,
            }).ToList();

            //prepare view model
            var viewModel = new AuthorsViewModel
            {
                Search = search,
                Authors = new PaginationList<AuthorViewModel>(
                    authorsList,
                    pagedAuthors.TotalItems,
                    pagedAuthors.PageIndex,
                    pagedAuthors.PageSize)
            };

            return View(viewModel);
        }
        [HttpGet]
        public async Task<IActionResult> AddAuthor()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddAuthor(AuthorViewModel model)
        {

            if(ModelState.IsValid)
            {
                var author = new Author
                {
                    Name = model.Name,
                    Biography = model.Biography,
                };

                await _authorService.AddAuthorAsync(author);
                return RedirectToAction("Index");
            }
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> EditAuthor(int id)
        {
            var author = await _authorService.GetAuthorByIdAsync(id);

            var model = new AuthorViewModel
            {
                Id = author.Id,
                Name = author.Name,
                Biography= author.Biography,
            };
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> EditAuthor(AuthorViewModel model)
        {
            if(ModelState.IsValid)
            {
                var author = await _authorService.GetAuthorByIdAsync(model.Id);

                if (author == null)
                    return NotFound();

                author.Name = model.Name;
                author.Biography = model.Biography;

                await _authorService.EditAuthorAsync(author);

                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var author = await _authorService.GetAuthorByIdAsync(id);
            return View(author);
        }
        [HttpPost, ActionName("DeleteAuthor")]
        public async Task<IActionResult> DeleteConfirmation(int id)
        {
            var author = await _authorService.GetAuthorByIdAsync(id);
            if (author != null)
            {
                await _authorService.DeleteAuthorAsync(author.Id);
            }
            return RedirectToAction("Index");
        }
    }
}
