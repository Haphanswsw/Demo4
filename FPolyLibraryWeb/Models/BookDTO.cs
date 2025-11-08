namespace FPolyLibraryWeb.Models
{
    public class BookDTO
    {
        public int BookId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Author { get; set; }

        public string Isbn { get; set; } = string.Empty;

        public int? PublishedYear { get; set; }
    }
}
