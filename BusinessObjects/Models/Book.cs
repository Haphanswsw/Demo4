using System;
using System.Collections.Generic;

namespace BusinessObjects.Models;

public partial class Book
{
    public int BookId { get; set; }

    public string Title { get; set; } = null!;

    public string? Author { get; set; }

    public string Isbn { get; set; } = null!;

    public int? PublishedYear { get; set; }

    public int? LibrarianId { get; set; }

    public virtual ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();

    public virtual User? Librarian { get; set; }
}
