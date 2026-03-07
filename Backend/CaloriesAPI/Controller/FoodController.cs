using CaloriesAPI.Service;
using Microsoft.AspNetCore.Mvc;

namespace CaloriesAPI.Controller
{
    [ApiController]
    [Route("[controller]")]
    public class FoodController : ControllerBase
    {
        private readonly FoodService _foodService;

        FoodController(FoodService foodService)
        {
            _foodService = foodService;
        }

        [HttpGet]
        public async Task<IActionResult> GetFoodForUserName()
        {
            var username = User.Identity?.Name;
        }
    }
}
