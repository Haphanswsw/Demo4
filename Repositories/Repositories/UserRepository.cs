using BusinessObjects.Models;
using DataAccessObjects.DataAccessLayer;
using Microsoft.EntityFrameworkCore;


namespace Repositories.Repositories
{
 // UserRepository.cs
	public class UserRepository : IUserRepository
	{
		private readonly UserDAO _dao;

        public UserRepository(UserDAO dao)
        { 
            _dao = dao; 
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _dao.GetAllAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _dao.GetByIdAsync(id);
        }

        public async Task AddAsync(User user)
        {
            await _dao.AddAsync(user);
        }

        public async Task UpdateAsync(User user)
        {
            await _dao.UpdateAsync(user);
        }

        public async Task DeleteAsync(int id)
        {
            await _dao.DeleteAsync(id);
        }
	}
}
