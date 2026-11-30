using Microsoft.EntityFrameworkCore;
using ReyhanOdevDagitimPortali.Data;
using ReyhanOdevDagitimPortali.Models;

namespace ReyhanOdevDagitimPortali.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> AuthenticateAsync(string userName, string password);
        Task<User?> GetByUserNameAsync(string userName);
        Task<IEnumerable<User>> GetTeachersAsync();
        Task<IEnumerable<User>> GetStudentsAsync();
    }

    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<User?> AuthenticateAsync(string userName, string password)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.UserName == userName && u.Password == password);
        }

        public async Task<User?> GetByUserNameAsync(string userName)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.UserName == userName);
        }

        public async Task<IEnumerable<User>> GetTeachersAsync()
        {
            return await _dbSet.Where(u => u.Role == UserRole.Ogretmen || u.Role == UserRole.Admin).ToListAsync();
        }

        public async Task<IEnumerable<User>> GetStudentsAsync()
        {
            return await _dbSet.Where(u => u.Role == UserRole.Ogrenci).ToListAsync();
        }
    }
}
