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
    public class BorrowerAPIController : ControllerBase
    {
        private readonly IBorrowerService _borrowerService;
        public BorrowerAPIController(IBorrowerService borrowerService)
        {
            _borrowerService = borrowerService;
        }
        #region get all borrowers
        [HttpGet]
        public async Task<IActionResult> GetBorrowers()
        {
            var borrower = await _borrowerService.GetAllBorrowersAsync();
            return Ok(borrower);
        }
        #endregion

        #region get borrower details
        [HttpGet("{id}")]
        public async Task<ActionResult> GetBorrowerDetails(int id)
        {
            var borrower = await _borrowerService.GetBorrowerByIdAsync(id);

            if (borrower == null)
                return NotFound();

            return Ok(borrower);
        }
        #endregion

        #region Add a borrower
        [HttpPost]
        public async Task<ActionResult> AddBorrower(Borrower newBorrower)
        {
            if (newBorrower == null)
                return BadRequest();

           var addedBorrower= await _borrowerService.AddBorrowerAsync(newBorrower);

            return CreatedAtAction(nameof(AddBorrower), new {id = addedBorrower.Id}, addedBorrower);
        }
        #endregion

        #region Update a Borrower
        [HttpPut("{id}")]
        public async Task<ActionResult> EditBorrower(int id, Borrower editedBorrower)
        {
            var borrower = await _borrowerService.EditBorrowerAsync(id,editedBorrower);

            if(borrower == null)
                return NotFound();

            return NoContent();
        }
        #endregion

        #region delete a borrower
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBorrower(int id)
        {
            var borrower = await _borrowerService.DeleteBorrowerAsync(id);

            if (borrower == null)
                return NotFound();

            return NoContent();
        }
        #endregion

        #region Assign a Book
        [HttpPost("{bookId}/to/{borrowerId}")]
        public async Task<ActionResult> AssignBook(int bookId, int borrowerId)
        {
            var book = await _borrowerService.AssignBookAsync(bookId,borrowerId);

            return NoContent();

        }
        #endregion
    }
}
