using Microsoft.Extensions.Logging;
using Restaurants.Domain.Repositories;
using AutoMapper;
using Restaurants.Domain.Entities;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Application.Restaurants.Services;

namespace Restaurants.Application.Services;

internal class RestaurantService(IRestaurantsRepository restaurantsRepository, ILogger<RestaurantService> logger, IMapper mapper) : IRestaurantService
{
    public async Task<int> CreateRestaurants(CreateRestaurantDto restaurant)
    {
        var restaurantEntity = mapper.Map<Restaurant>(restaurant);
        var restaurantId = await restaurantsRepository.CreateRestaurant(restaurantEntity);
        return restaurantId;
    }

    public async Task<IEnumerable<RestaurantDto>> GetAllRestaurantsAsync()
    {
        logger.LogInformation($"GetAllRestaurants");
        var restaurants = await restaurantsRepository.GetAllRestaurantsAsync();
        var restaurantDto = mapper.Map<IEnumerable<RestaurantDto>>(restaurants);
        return restaurantDto!;
    }

    public async Task<RestaurantDto> GetRestaurantByIdAsync(int id)
    {
        logger.LogInformation($"GetRestaurantById");
        var restaurant = await restaurantsRepository.GetRestaurantByIdAsync(id);
        var restaurantDto = mapper.Map<RestaurantDto>(restaurant);
        return restaurantDto!;
    }
}
