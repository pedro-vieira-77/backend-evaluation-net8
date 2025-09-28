using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Carts.GetCart;

/// <summary>
/// Query for retrieving a cart by its ID
/// </summary>
public class GetCartQuery : IRequest<GetCartResult>
{
    /// <summary>
    /// Gets or sets the ID of the cart to retrieve.
    /// </summary>
    public Guid Id { get; set; }

    public GetCartQuery(Guid id)
    {
        Id = id;
    }
}