using LibraryExercise.Models;
using System.ComponentModel.DataAnnotations;

namespace LibraryExercise.Models
{
    public class BorrowerViewModel
    {
        public int Id { get; set; }

        public required string Name { get; set; }
        public required string Email { get; set; }
        public virtual List<int> BooksIds { get; set; } = new List<int>();
        public virtual List<string> BooksNames { get; set; } = new List<string>();
    }
}
