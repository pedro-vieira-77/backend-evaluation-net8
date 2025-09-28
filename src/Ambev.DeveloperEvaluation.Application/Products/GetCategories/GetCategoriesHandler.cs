using MediatR;
using Ambev.DeveloperEvaluation.Domain.Repositories;

namespace Ambev.DeveloperEvaluation.Application.Products.GetCategories;

/// <summary>
/// Handler for processing GetCategoriesQuery requests
/// </summary>
public class GetCategoriesHandler : IRequestHandler<GetCategoriesQuery, IEnumerable<string>>
{
    private readonly IProductRepository _productRepository;

    /// <summary>
    /// Initializes a new instance of GetCategoriesHandler
    /// </summary>
    /// <param name="productRepository">The product repository</param>
    public GetCategoriesHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    /// <summary>
    /// Handles the GetCategoriesQuery request
    /// </summary>
    /// <param name="request">The GetCategories query</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of product categories</returns>
    public async Task<IEnumerable<string>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        return await _productRepository.GetCategoriesAsync(cancellationToken);
    }
}