using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Services;

namespace Restaurants.API.Contollers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantsController(IRestaurantService restaurantService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<string>>> GetAllRestuarnts()
        {

            var restaurants = await restaurantService.GetAllRestaurantsAsync();
            return Ok(restaurants);
        }



        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<string>>> GetRestuarntById(int id)
        {
            var restaurant = await restaurantService.GetRestaurantByIdAsync(id);
            if (restaurant is null)
                return NotFound("restaurant not found");
            return Ok(restaurant);
        }
    }
}
