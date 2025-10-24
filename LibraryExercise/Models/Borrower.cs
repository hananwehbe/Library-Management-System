using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryExercise.Models
{
    public class Borrower
    {
        public int Id { get; set; }

        [MaxLength(40)]
        public required string Name { get; set; }

        [MaxLength(100), DataType(DataType.EmailAddress)]
        public required string Email { get; set; }

        //[JsonIgnore]
        public virtual List<Book> Books { get; set; } = new List<Book>();
    }
}
