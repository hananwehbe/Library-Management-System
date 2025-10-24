using System.ComponentModel.DataAnnotations;

namespace LibraryExercise.Models
{
    public class BookViewModel
    {
        public  int Id { get; set; }

        public required string Title { get; set; }

        //public required string Author { get; set; }

        public int? Year { get; set; }
        public bool IsAvailable { get; set; } = true;

        public virtual Borrower? Borrower { get; set; }

        public int? AuthorId { get; set; }   

        public string? AuthorName { get; set; }
    }
}
