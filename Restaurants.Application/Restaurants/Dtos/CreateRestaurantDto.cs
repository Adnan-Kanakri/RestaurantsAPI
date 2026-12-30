using System.ComponentModel.DataAnnotations;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Restaurants.Dtos;


public class CreateRestaurantDto
{

    // [StringLength(100, MinimumLength = 3, ErrorMessage = "length must be between 3 and 100")]
    public string Name { get; set; }
    public string? Description { get; set; }
    [Required(ErrorMessage = "Insert a valid category")]
    public string Category { get; set; }

    [EmailAddress(ErrorMessage = "insert a valid email address")]
    public string ContactEmail { get; set; }

    [Phone(ErrorMessage = "insert a valid phone number")]
    public string ContactNumber { get; set; }

    public bool HasDelivery { get; set; } = default;

    public Address address { get; set; }


}

