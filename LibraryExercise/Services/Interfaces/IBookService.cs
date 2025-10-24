using LibraryExercise.Models;

namespace LibraryExercise.Services.Interfaces
{
    public interface IBookService
    {
        Task<List<Book>> GetAllBooksAsync();
        Task<Book> GetBookByIdAsync(int id);
        
        Task<Book> AddBookAsync(Book newBook);
        Task<bool> EditBookAsync(int id, Book editedBook);
        Task<bool> DeleteBookAsync(int id);
    }
}
