using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant;

/*
    first : command shape 
    second : return type

*/

public class CreateRestaurantCommandHandler(IRestaurantsRepository restaurantsRepository, ILogger<CreateRestaurantCommandHandler> logger, IMapper mapper) : IRequestHandler<CreateRestaurantCommand, int>
{
    public async Task<int> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Create a new restaurants");
        var restaurantEntity = mapper.Map<Restaurant>(request);
        var restaurantId = await restaurantsRepository.CreateRestaurant(restaurantEntity);
        return restaurantId;
    }
}
