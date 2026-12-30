using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Restaurants.Application.Restaurants.Services;
using Restaurants.Application.Services;

namespace Restaurants.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddApplicationService(this IServiceCollection services)
    {

        var applicationAssembly = typeof(ServiceCollectionExtensions).Assembly;

        // services.AddScoped<IRestaurantService, RestaurantService>();

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(applicationAssembly));



        services.AddAutoMapper(cfg => { }, AppDomain.CurrentDomain.GetAssemblies());

        services.AddValidatorsFromAssemblies(AppDomain.CurrentDomain.GetAssemblies());
    }

}
