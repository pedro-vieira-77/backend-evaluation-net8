using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Common.Models;
using Microsoft.EntityFrameworkCore;

namespace Ambev.DeveloperEvaluation.ORM.Repositories;

/// <summary>
/// Implementation of ICartRepository using Entity Framework Core
/// </summary>
public class CartRepository : ICartRepository
{
    private readonly DefaultContext _context;

    /// <summary>
    /// Initializes a new instance of CartRepository
    /// </summary>
    /// <param name="context">The database context</param>
    public CartRepository(DefaultContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Creates a new cart in the database
    /// </summary>
    /// <param name="cart">The cart to create</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The created cart</returns>
    public async Task<Cart> CreateAsync(Cart cart, CancellationToken cancellationToken = default)
    {
        _context.Carts.Add(cart);
        await _context.SaveChangesAsync(cancellationToken);
        return cart;
    }

    /// <summary>
    /// Retrieves a cart by its unique identifier
    /// </summary>
    /// <param name="id">The unique identifier of the cart</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The cart if found, null otherwise</returns>
    public async Task<Cart?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Carts
            .Include(c => c.Products)
                .ThenInclude(ci => ci.Product)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    /// <summary>
    /// Retrieves all carts with pagination
    /// </summary>
    /// <param name="page">Page number (1-based)</param>
    /// <param name="size">Number of items per page</param>
    /// <param name="orderBy">Ordering criteria</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A paginated list of carts</returns>
    public async Task<PaginatedList<Cart>> GetAllAsync(int page, int size, string? orderBy = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Carts
            .Include(c => c.Products)
                .ThenInclude(ci => ci.Product)
            .AsQueryable();

        // Apply ordering if specified
        if (!string.IsNullOrEmpty(orderBy))
        {
            query = ApplyOrdering(query, orderBy);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling((double)totalCount / size);

        var carts = await query
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return new PaginatedList<Cart>
        {
            Data = carts,
            CurrentPage = page,
            TotalPages = totalPages,
            TotalItems = totalCount
        };
    }

    /// <summary>
    /// Updates an existing cart in the database
    /// </summary>
    /// <param name="cart">The cart to update</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated cart</returns>
    public async Task<Cart> UpdateAsync(Cart cart, CancellationToken cancellationToken = default)
    {
        _context.Carts.Update(cart);
        await _context.SaveChangesAsync(cancellationToken);
        return cart;
    }

    /// <summary>
    /// Deletes a cart from the database
    /// </summary>
    /// <param name="id">The unique identifier of the cart to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if the cart was deleted, false if not found</returns>
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cart = await GetByIdAsync(id, cancellationToken);
        if (cart == null)
            return false;

        _context.Carts.Remove(cart);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <summary>
    /// Applies ordering to the query based on the orderBy parameter
    /// </summary>
    private static IQueryable<Cart> ApplyOrdering(IQueryable<Cart> query, string orderBy)
    {
        // Simple ordering implementation
        var parts = orderBy.Split(',');
        foreach (var part in parts)
        {
            var trimmedPart = part.Trim();
            var isDescending = trimmedPart.EndsWith(" desc", StringComparison.OrdinalIgnoreCase);
            var propertyName = isDescending
                ? trimmedPart.Substring(0, trimmedPart.Length - 5).Trim()
                : trimmedPart.Replace(" asc", "", StringComparison.OrdinalIgnoreCase).Trim();

            query = propertyName.ToLower() switch
            {
                "userid" => isDescending ? query.OrderByDescending(c => c.UserId) : query.OrderBy(c => c.UserId),
                "date" => isDescending ? query.OrderByDescending(c => c.Date) : query.OrderBy(c => c.Date),
                "id" => isDescending ? query.OrderByDescending(c => c.Id) : query.OrderBy(c => c.Id),
                _ => query.OrderBy(c => c.Id) // Default ordering
            };
        }
        return query;
    }
}