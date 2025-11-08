using BusinessObjects.Models;
using DataAccessObjects.DataAccessLayer;
using Microsoft.EntityFrameworkCore;


namespace Repositories.Repositories
{
 // BorrowingRepository.cs
	public class BorrowingRepository : IBorrowingRepository
	{
		private readonly BorrowingDAO _dao;

        public BorrowingRepository(BorrowingDAO dao)
        { 
            _dao = dao; 
        }

        public async Task<List<Borrowing>> GetAllAsync()
        {
            return await _dao.GetAllAsync();
        }

        public async Task<Borrowing?> GetByIdAsync(int id)
        {
            return await _dao.GetByIdAsync(id);
        }

        public async Task AddAsync(Borrowing borrowing)
        {
            await _dao.AddAsync(borrowing);
        }

        public async Task UpdateAsync(Borrowing borrowing)
        {
            await _dao.UpdateAsync(borrowing);
        }

        public async Task DeleteAsync(int id)
        {
            await _dao.DeleteAsync(id);
        }
	}
}
