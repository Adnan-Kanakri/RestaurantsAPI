
using MediatR;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Restaurants.Commands.UpdateRestaurant;

public class UpdateRestaurantCommand : IRequest<RestaurantDto?>
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public string Category { get; set; }

    public string ContactEmail { get; set; }

    public string ContactNumber { get; set; }

    public bool HasDelivery { get; set; } = default;

    public Address address { get; set; }
}
