using System.ComponentModel.DataAnnotations;

namespace LibraryExercise.Models
{
    public class AuthorViewModel
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        public required string Biography { get; set; }

        public ICollection<Book>? Books { get; set; } 
    }
}
