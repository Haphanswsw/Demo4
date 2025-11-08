using BusinessObjects.Models;


namespace Repositories.Repositories
{
 // IBorrowingRepository.cs
	public interface IBorrowingRepository
	{

        Task<List<Borrowing>> GetAllAsync();

        Task<Borrowing?> GetByIdAsync(int id);

        Task AddAsync(Borrowing borrowing);

        Task UpdateAsync(Borrowing borrowing);

        Task DeleteAsync(int id);
	}
}
