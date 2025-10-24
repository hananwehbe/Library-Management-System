using LibraryExercise.Models;

namespace LibraryExercise.Services.Interfaces
{
    public interface IBorrowerService
    {
        Task<List<Borrower>> GetAllBorrowersAsync();
        Task<Borrower> GetBorrowerByIdAsync(int id);
        //added
        Task<bool> IsEmailExistingAsync(string email);
        Task<List<Book>> GetAllAvailableBooksAsync();
        Task<Borrower> AddBorrowerAsync(Borrower newBorrower);
        Task<bool> EditBorrowerAsync(int id, Borrower editedBorrower);

        Task<bool> DeleteBorrowerAsync(int id);

        Task<bool> AssignBookAsync(int bookId, int borrowId);

        Task<List<Book>> GetSelectedBooksAsync(List<int> bookIds);

    }
}
