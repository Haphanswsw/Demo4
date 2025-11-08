using BusinessObjects.Models;
using DataAccessObjects.DataAccessLayer;
using Microsoft.EntityFrameworkCore;


namespace Repositories.Repositories
{
 // BookRepository.cs
	public class BookRepository : IBookRepository
	{
		private readonly BookDAO _dao;

        public BookRepository(BookDAO dao)
        { 
            _dao = dao; 
        }

        public async Task<List<Book>> GetAllAsync()
        {
            return await _dao.GetAllAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _dao.GetByIdAsync(id);
        }

        public async Task AddAsync(Book book)
        {
            await _dao.AddAsync(book);
        }

        public async Task UpdateAsync(Book book)
        {
            await _dao.UpdateAsync(book);
        }

        public async Task DeleteAsync(int id)
        {
            await _dao.DeleteAsync(id);
        }
	}
}
