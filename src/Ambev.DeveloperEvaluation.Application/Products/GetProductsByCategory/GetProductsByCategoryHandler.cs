using AutoMapper;
using MediatR;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Common.Models;
using Ambev.DeveloperEvaluation.Application.Products.GetProducts;

namespace Ambev.DeveloperEvaluation.Application.Products.GetProductsByCategory;

/// <summary>
/// Handler for processing GetProductsByCategoryQuery requests
/// </summary>
public class GetProductsByCategoryHandler : IRequestHandler<GetProductsByCategoryQuery, PaginatedList<GetProductsResult>>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    /// <summary>
    /// Initializes a new instance of GetProductsByCategoryHandler
    /// </summary>
    /// <param name="productRepository">The product repository</param>
    /// <param name="mapper">The AutoMapper instance</param>
    public GetProductsByCategoryHandler(
        IProductRepository productRepository,
        IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// Handles the GetProductsByCategoryQuery request
    /// </summary>
    /// <param name="request">The GetProductsByCategory query</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A paginated list of products in the specified category</returns>
    public async Task<PaginatedList<GetProductsResult>> Handle(GetProductsByCategoryQuery request, CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetByCategoryAsync(request.Category, request.Page, request.Size, request.OrderBy, cancellationToken);

        return new PaginatedList<GetProductsResult>
        {
            Data = _mapper.Map<List<GetProductsResult>>(products.Data),
            CurrentPage = products.CurrentPage,
            TotalPages = products.TotalPages,
            TotalItems = products.TotalItems
        };
    }
}