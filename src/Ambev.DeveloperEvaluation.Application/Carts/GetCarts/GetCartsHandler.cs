using AutoMapper;
using MediatR;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Common.Models;

namespace Ambev.DeveloperEvaluation.Application.Carts.GetCarts;

/// <summary>
/// Handler for processing GetCartsQuery requests
/// </summary>
public class GetCartsHandler : IRequestHandler<GetCartsQuery, PaginatedList<GetCartsResult>>
{
    private readonly ICartRepository _cartRepository;
    private readonly IMapper _mapper;

    /// <summary>
    /// Initializes a new instance of GetCartsHandler
    /// </summary>
    /// <param name="cartRepository">The cart repository</param>
    /// <param name="mapper">The AutoMapper instance</param>
    public GetCartsHandler(
        ICartRepository cartRepository,
        IMapper mapper)
    {
        _cartRepository = cartRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// Handles the GetCartsQuery request
    /// </summary>
    /// <param name="request">The GetCarts query</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A paginated list of carts</returns>
    public async Task<PaginatedList<GetCartsResult>> Handle(GetCartsQuery request, CancellationToken cancellationToken)
    {
        var carts = await _cartRepository.GetAllAsync(request.Page, request.Size, request.OrderBy, cancellationToken);

        return new PaginatedList<GetCartsResult>
        {
            Data = _mapper.Map<List<GetCartsResult>>(carts.Data),
            CurrentPage = carts.CurrentPage,
            TotalPages = carts.TotalPages,
            TotalItems = carts.TotalItems
        };
    }
}