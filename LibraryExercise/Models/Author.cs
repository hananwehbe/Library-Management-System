using System.ComponentModel.DataAnnotations;

namespace LibraryExercise.Models
{
    public class Author
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public required string Name { get; set; }

        [MaxLength(250)]
        public required string Biography { get; set; }

        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
