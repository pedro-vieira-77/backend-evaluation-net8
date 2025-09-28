using AutoMapper;
using MediatR;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;

namespace Ambev.DeveloperEvaluation.Application.Carts.UpdateCart;

/// <summary>
/// Handler for processing UpdateCartCommand requests
/// </summary>
public class UpdateCartHandler : IRequestHandler<UpdateCartCommand, UpdateCartResult?>
{
    private readonly ICartRepository _cartRepository;
    private readonly IMapper _mapper;

    /// <summary>
    /// Initializes a new instance of UpdateCartHandler
    /// </summary>
    /// <param name="cartRepository">The cart repository</param>
    /// <param name="mapper">The AutoMapper instance</param>
    public UpdateCartHandler(
        ICartRepository cartRepository,
        IMapper mapper)
    {
        _cartRepository = cartRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// Handles the UpdateCartCommand request
    /// </summary>
    /// <param name="command">The UpdateCart command</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated cart details if found, null otherwise</returns>
    public async Task<UpdateCartResult?> Handle(UpdateCartCommand command, CancellationToken cancellationToken)
    {
        var existingCart = await _cartRepository.GetByIdAsync(command.Id, cancellationToken);

        if (existingCart == null)
            return null;

        // Update properties on the existing tracked entity instead of creating a new one
        _mapper.Map(command, existingCart);

        var result = await _cartRepository.UpdateAsync(existingCart, cancellationToken);

        return _mapper.Map<UpdateCartResult>(result);
    }
}