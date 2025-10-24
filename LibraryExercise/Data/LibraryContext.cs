using LibraryExercise.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryExercise.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options)
           : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Author>().HasData(
                new Author() { Id = 1, Name= "Jane Austen", Biography= "Jane Austen (born 1775 in Steventon, Hampshire) was an English novelist known for her witty depictions of middle- and upper-class life in works such as *Pride and Prejudice*, *Sense and Sensibility*, and *Emma*.\r\n" },
                new Author() { Id= 2, Name= "Leo Tolstoy", Biography= "Leo Tolstoy was a Russian novelist, philosopher, and social reformer born in 1828 who is considered one of the greatest writers of all time" },
                new Author() { Id= 3, Name= "William Shakespeare", Biography= "William Shakespeare was an English playwright, poet, and actor from 1564 to 1616, celebrated as the greatest writer in the English language and the world's pre-eminent dramatist." }
                );
        }
        public DbSet<Book> Books { get; set; }
        public DbSet<Borrower> Borrowers { get; set; }
        public DbSet<Author> Authors { get; set; }


    }
}
