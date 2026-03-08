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
            var username = GetAuthenticatedUsername();

            var createdMeal = await _mealService.CreateMealForUsername(username, mealReq);
            return Ok(createdMeal);
        }

        [HttpGet]
        public async Task<IActionResult> GetMeals([FromQuery] string? date)
        {
            var username = GetAuthenticatedUsername();

            var meals = await _mealService.GetMealsForUsername(username, date);
            return Ok(meals);
        }

        [HttpPatch("{mealId:int}")]
        public async Task<IActionResult> PatchMeal(int mealId, [FromBody] List<CreateMealReq> mealReq)
        {
            var username = GetAuthenticatedUsername();

            var patchedMeal = await _mealService.PatchMealForUsername(username, mealId, mealReq);
            return Ok(patchedMeal);
        }


        [HttpDelete("{mealId:int}")]
        public async Task<IActionResult> DeleteMeal(int mealId)
        {
            var username = GetAuthenticatedUsername();

            await _mealService.DeleteMealForUsername(username, mealId);
            return NoContent();
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary([FromQuery] string? from, [FromQuery] string? to)
        {
            var username = GetAuthenticatedUsername();

            var summary = await _mealService.GetSummary(username, from, to);
            return Ok(summary);
        }



        private string GetAuthenticatedUsername()
        {
            var username = User.Identity?.Name;
            if (string.IsNullOrWhiteSpace(username))
                throw new AppException("User neautentificat", 401);

            return username;
        }
    }
}
