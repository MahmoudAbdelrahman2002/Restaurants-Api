using AutoMapper;
using Restaurants.Application.Command.CreateRestaurant;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Restaurants.Dtos;

public class RestaurantsProfile:Profile
{
    public RestaurantsProfile()
    {
        CreateMap<CreateRestaurantCommand, Domain.Entities.Restaurant>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Domain.Entities.Address
            {
                City = src.City,
                Street = src.Street,
                PostalCode = src.PostalCode
            })).ReverseMap();



        CreateMap<Domain.Entities.Restaurant, RestaurantDto>()
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
            .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
            .ForMember(dest => dest.PostalCode, opt => opt.MapFrom(src => src.Address.PostalCode))
            .ForMember(dest => dest.Dishes, opt => opt.MapFrom(src => src.Dishes));

    }

}
