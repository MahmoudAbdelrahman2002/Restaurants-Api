using AutoMapper;
using Restaurants.Application.Command.CreateRestaurant;
using Restaurants.Application.Command.UpdateRestaurant;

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
            }))
            .ForMember(dest => dest.Category, opt => opt.Ignore())
            .ReverseMap();

        CreateMap<UpdateRestaurantCommand, Domain.Entities.Restaurant>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Domain.Entities.Address
            {
                City = src.City,
                Street = src.Street,
                PostalCode = src.PostalCode
            }))
            .ForMember(dest => dest.Category, opt => opt.Ignore())
            .ForMember(dest => dest.Owner, opt => opt.Ignore())
            .ForMember(dest => dest.OwnerId, opt => opt.Ignore())
            .ForMember(dest => dest.Dishes, opt => opt.Ignore())
            .ForMember(dest => dest.LogoUrl, opt => opt.Ignore());

        CreateMap<Domain.Entities.Restaurant, RestaurantDto>()
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty))
            .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.CategoryId))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address != null ? src.Address.City : null))
            .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address != null ? src.Address.Street : null))
            .ForMember(dest => dest.PostalCode, opt => opt.MapFrom(src => src.Address != null ? src.Address.PostalCode : null))
            .ForMember(dest => dest.Dishes, opt => opt.MapFrom(src => src.Dishes));
    }
}
