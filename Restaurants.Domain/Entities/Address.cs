using System.ComponentModel.DataAnnotations;

namespace Restaurants.Domain.Entities
{
    public class Address
    {
        public string City { get; set; } = string.Empty;

        public string Street { get; set; } = string.Empty;

        // [RegularExpression(@"^\d{2}-\d{3}$", ErrorMessage = "insert a valid postal code (xx-xxx)")]
        public string PostalCode { get; set; } = string.Empty;

    }
}