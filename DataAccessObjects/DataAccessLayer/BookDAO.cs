using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;


namespace DataAccessObjects.DataAccessLayer
{
 // BookDAO.cs
	public class BookDAO
	{
		private readonly Fa25Prn232Context _context;

        public BookDAO(Fa25Prn232Context context)
        { 
            _context = context; 
        }

        public async Task<List<Book>> GetAllAsync()
        {
            return await _context.Books
                .ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _context.Books
                .FirstOrDefaultAsync(c => c.BookId == id);
        }

        public async Task AddAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Book book)
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
            }
        }
	}
}
