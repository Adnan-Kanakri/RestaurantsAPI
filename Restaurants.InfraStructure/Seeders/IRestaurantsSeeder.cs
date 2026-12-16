using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.InfraStructure.Seeders
{
    public interface IRestaurantsSeeder
    {
        Task Seed();
    }
}
