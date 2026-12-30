using AutoMapper;
using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
using Restaurants.Application.Restaurants.Commands.UpdateRestaurant;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Restaurants.Dtos;

public class RestaurantProfile : Profile
{

    public RestaurantProfile()
    {
        CreateMap<Restaurant, RestaurantDto>().ForMember(d => d.City, opt => opt.MapFrom(o => o.Address == null ? null : o.Address.City))
            .ForMember(d => d.PostalCode, opt => opt.MapFrom(o => o.Address == null ? null : o.Address.PostalCode))
            .ForMember(d => d.Street, opt => opt.MapFrom(o => o.Address == null ? null : o.Address.Street))
            .ForMember(d => d.Dishes, opt => opt.MapFrom(o => o.Dishes));
        CreateMap<CreateRestaurantDto, Restaurant>();
        CreateMap<CreateRestaurantCommand, Restaurant>();
        CreateMap<UpdateRestaurantCommand, Restaurant>()
        .ForMember(d => d.Id, opt => opt.Ignore());
    }
}

