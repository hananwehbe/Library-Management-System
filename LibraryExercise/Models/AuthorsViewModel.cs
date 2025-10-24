namespace LibraryExercise.Models
{
    public class AuthorsViewModel
    {
        public string? Search { get; set; }
        public PaginationList<AuthorViewModel>? Authors { get; set; }
    }
}
