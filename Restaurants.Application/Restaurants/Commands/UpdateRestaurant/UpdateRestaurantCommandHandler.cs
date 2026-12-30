using System;
using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Commands.UpdateRestaurant;

public class UpdateRestaurantCommandHandler(IRestaurantsRepository restaurantsRepository, ILogger<UpdateRestaurantCommandHandler> logger, IMapper mapper) : IRequestHandler<UpdateRestaurantCommand, RestaurantDto?>
{
    public async Task<RestaurantDto?> Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Updating restaurant with id: {RestaurantId}", request.Id);
        var restaurant = await restaurantsRepository.GetRestaurantByIdAsync(request.Id);
        if (restaurant is null)
        {
            return null;
        }
        var updateRes = mapper.Map<Restaurant>(request);
        var updatedRestaurants = await restaurantsRepository.UpdateRestaurant(updateRes);
        var restaurantData = mapper.Map<RestaurantDto>(updatedRestaurants);
        return restaurantData;
    }
}
