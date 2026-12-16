using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Restaurants.Domain.Repositories;
using Restaurants.InfraStructure.DataBase;
using Restaurants.InfraStructure.Repositories;
using Restaurants.InfraStructure.Seeders;

namespace Restaurants.InfraStructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddInfraService(this IServiceCollection services,
             IConfiguration configuration,
             IHostEnvironment environment)
        {


     /* 
            add a pool of db connection with specific number to reduce the garbage collector work 
      */


            services.AddDbContextPool<RestaurantsDbContext>(optionsAction =>
            {
                optionsAction.UseSqlServer(configuration.GetConnectionString("Default"), option =>
                {
                    option.CommandTimeout(30);
                    option.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(5),
                        errorNumbersToAdd: null
                    );
                });
                if (environment.IsDevelopment())
                {
                    optionsAction.EnableSensitiveDataLogging();
                    optionsAction.EnableDetailedErrors();
                }
                // optionsAction.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            }, 128);


            services.AddScoped<IRestaurantsSeeder,RestaurantsSeeder>();
            services.AddScoped<IRestaurantsRepository, RestaurantsRepository>();



        }

    }
}
