using MediatR;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
using Restaurants.Application.Restaurants.Commands.DeleteRestaurant;
using Restaurants.Application.Restaurants.Commands.UpdateRestaurant;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Application.Restaurants.Queries.GetAllRestaurants;
using Restaurants.Application.Restaurants.Queries.GetRestaurantById;
using Restaurants.Application.Restaurants.Services;

namespace Restaurants.API.Contollers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantsController(//IRestaurantService restaurantService
        IMediator mediator
    ) : ControllerBase
    {
        [HttpGet]
        //[EndpointSummary("List all restaurants")]
        public async Task<ActionResult<IEnumerable<RestaurantDto>>> GetAllRestaurants()
        {
            var restaurants = await mediator.Send(new GetAllRestaurantsQuery());
            return Ok(restaurants);
        }



        [HttpGet("{id}")]
        //[EndpointSummary("Get a restaurant by ID")]
        //[ProducesResponseType<RestaurantDto>(StatusCodes.Status200OK)]
        //[ProducesResponseType<string>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RestaurantDto>> GetRestaurantById(int id)
        {
            var restaurant = await mediator.Send(new GetRestaurantByIdQuery(id));
            if (restaurant is null)
                return NotFound("restaurant not found");
            return Ok(restaurant);
        }

        [HttpPost]
        //[EndpointSummary("Create a restaurant")]
        //[ProducesResponseType(StatusCodes.Status201Created)]
        //[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> CreateRestaurants([FromBody] CreateRestaurantCommand restaurantDto)
        {
            var restaurant = await mediator.Send(restaurantDto);

            // var restaurant = await restaurantService.CreateRestaurants(restaurantDto);
            return CreatedAtAction(nameof(GetRestaurantById), new { id = restaurant }, null);
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<RestaurantDto>> DeleteRestaurant(int id)
        {
            var restaurant = await mediator.Send(new DeleteRestaurantCommand(id));
            if (restaurant)
                return NoContent();
            return NotFound(new
            {
                message = $"No Restaurant with the id = {id}"
            });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<RestaurantDto>> UpdateRestaurant(int id, [FromBody] UpdateRestaurantCommand restaurantDto)
        {

            var restaurant = await mediator.Send(restaurantDto);
            return Ok(restaurant);
        }



    }

}
