using LibraryExercise.Data;
using LibraryExercise.Models;
using LibraryExercise.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace LibraryExercise.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly LibraryContext _context;
        private readonly IMemoryCache _cache;

        public AuthorService(LibraryContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }
        #region get authors

        public async Task<List<Author>> GetAllAuthorsAsync()
        {
            //try getting data from cache first 
            if(!_cache.TryGetValue("authors_cache", out List<Author> authors))
            {
                //not found in cache so get from db
                 authors = await _context.Authors.ToListAsync();

                //save to cache for 5 minutes
                _cache.Set("authors_cache", authors, TimeSpan.FromMinutes(5));
            }
            
            return authors;
        }
        public IQueryable<Author> GetAllAuthorsQuery(string search)
        {
            var query = _context.Authors
                .Include(b => b.Books)
                .AsNoTracking()
                .AsQueryable();

            if(!string.IsNullOrEmpty(search))
            {
                query = query.Where(x => x.Name.Contains(search.Trim()));
            }
            return query;
        }
        #endregion

        #region get by id
        public async Task<Author> GetAuthorByIdAsync(int id)
        {
            var author = await _context.Authors
                .FirstOrDefaultAsync(x => x.Id == id);

            return author;

        }
        #endregion

        #region add author
        public async Task<Author> AddAuthorAsync(Author newAuthor)
        {
            _context.Authors.Add(newAuthor);
            await _context.SaveChangesAsync();

            _cache.Remove("authors_cache");

            return newAuthor;
        }
        #endregion

        #region edit author
        public async Task<bool> EditAuthorAsync( Author editedAuthor)
        {
            var author = await _context.Authors.FirstOrDefaultAsync(x => x.Id== editedAuthor.Id);

            if (author == null)
                return false;

            author.Name = editedAuthor.Name;
            author.Biography = editedAuthor.Biography;

            await _context.SaveChangesAsync();
            _cache.Remove("authors_cache");

            return true;

        }
        #endregion

        #region delete author
        public async Task<bool> DeleteAuthorAsync(int id)
        {
            var author = await _context.Authors.FirstOrDefaultAsync(x => x.Id == id);

            if (author == null) 
                return false;

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
            _cache.Remove("authors_cache");

            return true;
        }
        #endregion
    }
}
