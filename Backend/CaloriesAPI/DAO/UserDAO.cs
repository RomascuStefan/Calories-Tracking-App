using CaloriesAPI.Data;
using CaloriesAPI.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace CaloriesAPI.DAO
{
    public class UserDAO
    {
        private readonly AppDbContext _context;

        public UserDAO(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByUsername(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task Add(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }
    }
}