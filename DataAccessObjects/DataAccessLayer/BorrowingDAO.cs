using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;


namespace DataAccessObjects.DataAccessLayer
{
 // BorrowingDAO.cs
	public class BorrowingDAO
	{
		private readonly Fa25Prn232Context _context;

        public BorrowingDAO(Fa25Prn232Context context)
        { 
            _context = context; 
        }

        public async Task<List<Borrowing>> GetAllAsync()
        {
            return await _context.Borrowings
                .ToListAsync();
        }

        public async Task<Borrowing?> GetByIdAsync(int id)
        {
            return await _context.Borrowings
                .FirstOrDefaultAsync(c => c.BorrowId == id);
        }

        public async Task AddAsync(Borrowing borrowing)
        {
            _context.Borrowings.Add(borrowing);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Borrowing borrowing)
        {
            _context.Borrowings.Update(borrowing);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var borrowing = await _context.Borrowings.FindAsync(id);
            if (borrowing != null)
            {
                _context.Borrowings.Remove(borrowing);
                await _context.SaveChangesAsync();
            }
        }
	}
}
