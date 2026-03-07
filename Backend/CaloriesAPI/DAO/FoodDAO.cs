using CaloriesAPI.Data;
using CaloriesAPI.Exceptions;
using CaloriesAPI.Model.DTO.Request;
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

        public async Task<Food> AddFoodForUsername(string username, AddFoodReq request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
                throw new AppException("Utilizator inexistent", 404);

            var food = new Food
            {
                UserId = user.Id,
                Name = request.Name.Trim(),
                Calories = request.Calories,
                Protein = request.Protein,
                Fat = request.Fat,
                Carbs = request.Carbs
            };

            _context.Foods.Add(food);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                throw new AppException("Acest aliment exista deja", 400);
            }

            return food;
        }


    }
}
