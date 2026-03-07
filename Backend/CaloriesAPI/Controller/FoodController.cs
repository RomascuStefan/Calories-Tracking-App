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
            var username = User.Identity?.Name;

            if (string.IsNullOrWhiteSpace(username))
                throw new AppException("User neautentificat", 401);

            var result = await _foodService.getFoodByUsername(username);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddFoodForUsername([FromBody] AddFoodReq request)
        {
            var username = User.Identity?.Name;
            if (string.IsNullOrWhiteSpace(username))
                throw new AppException("User neautentificat", 401);

            var result = await _foodService.AddFoodForUsername(username, request);
            return Ok(result);
        }


    }
}
