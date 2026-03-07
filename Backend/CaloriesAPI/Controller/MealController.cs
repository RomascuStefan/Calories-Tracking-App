using CaloriesAPI.Exceptions;
using CaloriesAPI.Model.DTO.Request;
using CaloriesAPI.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CaloriesAPI.Controller
{
    
    [ApiController]
    [Authorize]
    [Route("[controller]")]
    public class MealController : ControllerBase
    {
        private readonly MealService _mealService;

        public MealController(MealService mealService)
        {
            _mealService = mealService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateMeal([FromBody] List<CreateMealReq> mealReq)
        {
            var username = User.Identity?.Name;
            if (string.IsNullOrWhiteSpace(username))
                throw new AppException("User neautentificat", 401);

            var createdMeal = await _mealService.CreateMealForUsername(username, mealReq);
            return Ok(createdMeal);
        }

        [HttpGet]
        public async Task<IActionResult> GetMeals([FromQuery] string? date)
        {
            var username = User.Identity?.Name;
            if (string.IsNullOrWhiteSpace(username))
                throw new AppException("User neautentificat", 401);

            var meals = await _mealService.GetMealsForUsername(username, date);
            return Ok(meals);
        }



    }
}
