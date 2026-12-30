
using MediatR;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantCommand : IRequest<int>
{
    public string Name { get; set; }
    public string? Description { get; set; }
    public string Category { get; set; }

    public string ContactEmail { get; set; }

    public string ContactNumber { get; set; }

    public bool HasDelivery { get; set; } = default;

    public Address address { get; set; }

}
