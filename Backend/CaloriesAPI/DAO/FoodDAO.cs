using CaloriesAPI.Data;
using CaloriesAPI.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace CaloriesAPI.DAO
{
    public class FoodDAO
    {
        private readonly AppDbContext _context;

        public FoodDAO(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Food>?> getFoodByUsername(string username)
        {
            return await _context.Foods
                .Include(f => f.User)
                .Where(f => f.User.Username == username)
                .ToListAsync();
        }


    }
}
