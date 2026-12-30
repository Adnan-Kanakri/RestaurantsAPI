using Restaurants.Domain.Entities;

namespace Restaurants.Domain.Repositories
{
    public interface IRestaurantsRepository
    {
        Task<IEnumerable<Restaurant>> GetAllRestaurantsAsync();

        Task<Restaurant> GetRestaurantByIdAsync(int id);

        Task DeleteRestaurant(Restaurant restaurant);

        Task<int> CreateRestaurant(Restaurant restaurant);

        Task<Restaurant> UpdateRestaurant(Restaurant restaurant);





    }
}
