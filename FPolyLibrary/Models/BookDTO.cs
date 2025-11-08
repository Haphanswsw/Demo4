namespace FPolyLibrary.Models
{
    public class BookDTO
    {
        public int BookId { get; set; }

        public string Title { get; set; } = null!;

        public string? Author { get; set; }

        public string Isbn { get; set; } = null!;

        public int? PublishedYear { get; set; }
    }
}
