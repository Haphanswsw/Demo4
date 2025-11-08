using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;


namespace DataAccessObjects.DataAccessLayer
{
 // UserDAO.cs
	public class UserDAO
	{
		private readonly Fa25Prn232Context _context;

        public UserDAO(Fa25Prn232Context context)
        { 
            _context = context; 
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users
                .ToListAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users
                .FirstOrDefaultAsync(c => c.UserId == id);
        }

        public async Task AddAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }
	}
}
