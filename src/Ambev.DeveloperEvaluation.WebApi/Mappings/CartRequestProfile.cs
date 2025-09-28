using Ambev.DeveloperEvaluation.Application.Carts.CreateCart;
using Ambev.DeveloperEvaluation.Application.Carts.UpdateCart;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.CreateCart;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart;
using AutoMapper;

namespace Ambev.DeveloperEvaluation.WebApi.Mappings;

/// <summary>
/// AutoMapper profile for Cart request mappings
/// </summary>
public class CartRequestProfile : Profile
{
    /// <summary>
    /// Initializes the mappings for Cart requests
    /// </summary>
    public CartRequestProfile()
    {
        // Request to Command mappings
        CreateMap<CreateCartRequest, CreateCartCommand>();
        CreateMap<UpdateCartRequest, UpdateCartCommand>();
    }
}