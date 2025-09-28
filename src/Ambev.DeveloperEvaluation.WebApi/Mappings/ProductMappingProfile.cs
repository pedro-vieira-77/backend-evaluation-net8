using AutoMapper;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Application.Products.CreateProduct;
using Ambev.DeveloperEvaluation.Application.Products.GetProduct;
using Ambev.DeveloperEvaluation.Application.Products.GetProducts;
using Ambev.DeveloperEvaluation.Application.Products.UpdateProduct;
using CreateProductRequest = Ambev.DeveloperEvaluation.WebApi.Features.Products.CreateProduct.CreateProductRequest;
using CreateProductResponse = Ambev.DeveloperEvaluation.WebApi.Features.Products.CreateProduct.CreateProductResponse;
using UpdateProductRequest = Ambev.DeveloperEvaluation.WebApi.Features.Products.UpdateProduct.UpdateProductRequest;
using UpdateProductResponse = Ambev.DeveloperEvaluation.WebApi.Features.Products.UpdateProduct.UpdateProductResponse;
using GetProductResponse = Ambev.DeveloperEvaluation.WebApi.Features.Products.GetProduct.GetProductResponse;
using GetProductsResponse = Ambev.DeveloperEvaluation.WebApi.Features.Products.GetProducts.GetProductsResponse;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Products;

/// <summary>
/// Profile for mapping between API requests/responses and application layer types
/// </summary>
public class ProductMappingProfile : Profile
{
    /// <summary>
    /// Initializes the mappings for Product operations
    /// </summary>
    public ProductMappingProfile()
    {
        // Request to Command mappings
        CreateMap<CreateProductRequest, CreateProductCommand>();
        CreateMap<Features.Products.ProductRatingRequest, ProductRating>();
        CreateMap<Features.Products.UpdateProduct.ProductRatingRequest, ProductRating>();
        CreateMap<UpdateProductRequest, UpdateProductCommand>();

        // Result to Response mappings
        CreateMap<CreateProductResult, CreateProductResponse>();
        CreateMap<GetProductResult, GetProductResponse>();
        CreateMap<GetProductsResult, GetProductsResponse>();
        CreateMap<UpdateProductResult, UpdateProductResponse>();

        // Domain to Response mappings
        CreateMap<ProductRating, Features.Products.GetProduct.ProductRatingResponse>();
        CreateMap<ProductRating, Features.Products.GetProducts.ProductRatingResponse>();
        CreateMap<ProductRating, Features.Products.UpdateProduct.ProductRatingResponse>();
        CreateMap<ProductRating, ProductRatingResponse>();
    }
}