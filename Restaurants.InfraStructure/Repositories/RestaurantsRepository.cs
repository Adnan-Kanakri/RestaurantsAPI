using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.InfraStructure.DataBase;

namespace Restaurants.InfraStructure.Repositories
{
    public class RestaurantsRepository(RestaurantsDbContext dbContext) : IRestaurantsRepository
    {
      public async Task<IEnumerable<Restaurant>> GetAllRestaurantsAsync()
        {
            return await dbContext.Restaurants.ToListAsync();
        }

        public async Task<Restaurant> GetRestaurantByIdAsync(int id)
        {
            return await dbContext.Restaurants.FindAsync(id);
        }
    }
}
