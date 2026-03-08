using CaloriesAPI.Exceptions;
using CaloriesAPI.Model.DTO.Request;
using CaloriesAPI.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CaloriesAPI.Controller
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class FoodController : ControllerBase
    {
        private readonly FoodService _foodService;

        public FoodController(FoodService foodService)
        {
            _foodService = foodService;
        }

        [HttpGet]
        public async Task<IActionResult> GetFoodForUsername()
        {
            var username = GetAuthenticatedUsername();

            var result = await _foodService.getFoodByUsername(username);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddFoodForUsername([FromBody] AddFoodReq request)
        {
            var username = GetAuthenticatedUsername();

            var result = await _foodService.AddFoodForUsername(username, request);
            return Ok(result);
        }

        [HttpPatch("{foodId:int}")]
        public async Task<IActionResult> PatchFoodForLoggedUser(int foodId, [FromBody] PatchFoodReq request)
        {
            var username = GetAuthenticatedUsername();

            var result = await _foodService.PatchFoodForUsername(username, foodId, request);
            return Ok(result);
        }

        [HttpDelete("{foodId:int}")]
        public async Task<IActionResult> DeleteFoodForLoggedUser(int foodId)
        {
            var username = GetAuthenticatedUsername();

            await _foodService.DeleteFoodForUsername(username, foodId);
            return NoContent();
        }

        [HttpPatch("{foodId:int}/favourite")]
        public async Task<IActionResult> SetFoodFavouriteForLoggedUser(int foodId)
        {
            var username = GetAuthenticatedUsername();

            var result = await _foodService.SetFoodFavouriteForUsername(username, foodId);
            return Ok(result);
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
