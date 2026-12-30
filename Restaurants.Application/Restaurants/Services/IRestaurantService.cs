
using Restaurants.Application.Restaurants.Dtos;

namespace Restaurants.Application.Restaurants.Services;

public interface IRestaurantService
{
    Task<IEnumerable<RestaurantDto>> GetAllRestaurantsAsync();

    Task<RestaurantDto> GetRestaurantByIdAsync(int id);

    Task<int> CreateRestaurants(CreateRestaurantDto restaurant);


}

