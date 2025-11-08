using BusinessObjects.Models;


namespace Repositories.Repositories
{
 // IUserRepository.cs
	public interface IUserRepository
	{

        Task<List<User>> GetAllAsync();

        Task<User?> GetByIdAsync(int id);

        Task AddAsync(User user);

        Task UpdateAsync(User user);

        Task DeleteAsync(int id);
	}
}
