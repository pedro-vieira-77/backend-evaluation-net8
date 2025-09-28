using AutoMapper;
using Ambev.DeveloperEvaluation.Application.Carts.CreateCart;
using Ambev.DeveloperEvaluation.Application.Carts.GetCart;
using Ambev.DeveloperEvaluation.Application.Carts.GetCarts;
using Ambev.DeveloperEvaluation.Application.Carts.UpdateCart;
using Ambev.DeveloperEvaluation.Domain.Entities;
using CreateCartRequest = Ambev.DeveloperEvaluation.WebApi.Features.Carts.CreateCart.CreateCartRequest;
using UpdateCartRequest = Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart.UpdateCartRequest;
using GetCartResponse = Ambev.DeveloperEvaluation.WebApi.Features.Carts.GetCart.GetCartResponse;
using GetCartsResponse = Ambev.DeveloperEvaluation.WebApi.Features.Carts.GetCarts.GetCartsResponse;
using CartDto = Ambev.DeveloperEvaluation.WebApi.Features.Carts.GetCarts.CartDto;
using CreateCartItemDto = Ambev.DeveloperEvaluation.WebApi.Features.Carts.CreateCart.CartItemDto;
using GetCartsCartItemDto = Ambev.DeveloperEvaluation.WebApi.Features.Carts.GetCarts.CartItemDto;
using UpdateCartItemDto = Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart.CartItemDto;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts;

/// <summary>
/// Profile for mapping between API requests/responses and application layer types
/// </summary>
public class CartMappingProfile : Profile
{
    /// <summary>
    /// Initializes the mappings for Cart operations
    /// </summary>
    public CartMappingProfile()
    {
        // Request to Command mappings
        CreateMap<CreateCartRequest, CreateCartCommand>();
        CreateMap<CreateCartItemDto, CreateCartItemRequest>();

        CreateMap<UpdateCartRequest, UpdateCartCommand>();
        CreateMap<UpdateCartItemDto, UpdateCartItemRequest>();

        // Result to DTO mappings  
        CreateMap<CreateCartResult, CartDto>();
        CreateMap<CreateCartItemResult, GetCartsCartItemDto>();

        CreateMap<GetCartResult, CartDto>();
        CreateMap<GetCartItemResult, GetCartsCartItemDto>();

        CreateMap<GetCartsResult, CartDto>();
        CreateMap<GetCartsItemResult, GetCartsCartItemDto>();

        CreateMap<UpdateCartResult, CartDto>();
        CreateMap<UpdateCartItemResult, GetCartsCartItemDto>();

        // Domain to Application mappings
        CreateMap<CreateCartCommand, Cart>()
            .ForMember(dest => dest.Products, opt => opt.MapFrom(src => src.Products));

        CreateMap<CreateCartItemRequest, CartItem>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CartId, opt => opt.Ignore())
            .ForMember(dest => dest.Cart, opt => opt.Ignore());

        CreateMap<UpdateCartCommand, Cart>()
            .ForMember(dest => dest.Products, opt => opt.MapFrom(src => src.Products));

        CreateMap<UpdateCartItemRequest, CartItem>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CartId, opt => opt.Ignore())
            .ForMember(dest => dest.Cart, opt => opt.Ignore());

        // Domain to Result mappings
        CreateMap<Cart, CreateCartResult>()
            .ForMember(dest => dest.Products, opt => opt.MapFrom(src => src.Products));

        CreateMap<CartItem, CreateCartItemResult>();

        CreateMap<Cart, GetCartResult>()
            .ForMember(dest => dest.Products, opt => opt.MapFrom(src => src.Products));

        CreateMap<CartItem, GetCartItemResult>();

        CreateMap<Cart, GetCartsResult>()
            .ForMember(dest => dest.Products, opt => opt.MapFrom(src => src.Products));

        CreateMap<CartItem, GetCartsItemResult>();

        CreateMap<Cart, UpdateCartResult>()
            .ForMember(dest => dest.Products, opt => opt.MapFrom(src => src.Products));

        CreateMap<CartItem, UpdateCartItemResult>();
    }
}