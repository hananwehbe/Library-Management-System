using LibraryExercise.Models;

namespace LibraryExercise.Services.Interfaces
{
    public interface IAuthorService
    {
        Task<List<Author>> GetAllAuthorsAsync();
        IQueryable<Author> GetAllAuthorsQuery(string search);
        Task<Author> GetAuthorByIdAsync(int id);
        Task<Author> AddAuthorAsync(Author newAuthor);
        Task<bool> EditAuthorAsync(Author editedAuthor);
        Task<bool> DeleteAuthorAsync(int id);
    }
}
