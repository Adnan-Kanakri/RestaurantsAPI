using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Services;

internal class RestaurantService(IRestaurantsRepository restaurantsRepository,ILogger<RestaurantService> logger) : IRestaurantService
{
    public async Task<IEnumerable<Restaurant>> GetAllRestaurantsAsync()
    {
        logger.LogInformation($"GetAllRestaurants");
        var restaurnats = await restaurantsRepository.GetAllRestaurantsAsync();
        return restaurnats;
    }

    public async Task<Restaurant> GetRestaurantByIdAsync(int id)
    {
        logger.LogInformation($"GetRestaurantById");
        var restaurnat = await restaurantsRepository.GetRestaurantByIdAsync(id);
        return restaurnat;
    }
}
