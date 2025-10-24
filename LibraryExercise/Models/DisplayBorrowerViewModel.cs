namespace LibraryExercise.Models
{
    public class DisplayBorrowerViewModel
    {
        public int Id { get; set; }

        public required string Name { get; set; }
        public required string Email { get; set; }

        public List<Book>? Book { get; set; }
    }
}
