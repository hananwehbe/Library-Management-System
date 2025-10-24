using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryExercise.Models
{
    public class Book
    {
        
        public int Id { get; set; }

        [MaxLength(40)]
        public required string Title { get; set; }

        public int? Year { get; set; }

        public bool IsAvailable { get; set; } = true;

        public int? BorrowerId { get; set; }
        [ForeignKey("BorrowerId")]
        public virtual Borrower? Borrower { get; set; }

        public int? AuthorId {  get; set; }
        [ForeignKey("AuthorId")]

        public virtual Author? Author { get; set; }

    }
}
