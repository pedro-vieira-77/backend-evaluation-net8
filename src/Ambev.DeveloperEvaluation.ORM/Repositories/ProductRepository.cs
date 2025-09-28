using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Common.Models;
using Microsoft.EntityFrameworkCore;

namespace Ambev.DeveloperEvaluation.ORM.Repositories;

/// <summary>
/// Implementation of IProductRepository using Entity Framework Core
/// </summary>
public class ProductRepository : IProductRepository
{
    private readonly DefaultContext _context;

    /// <summary>
    /// Initializes a new instance of ProductRepository
    /// </summary>
    /// <param name="context">The database context</param>
    public ProductRepository(DefaultContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Creates a new product in the database
    /// </summary>
    /// <param name="product">The product to create</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The created product</returns>
    public async Task<Product> CreateAsync(Product product, CancellationToken cancellationToken = default)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);
        return product;
    }

    /// <summary>
    /// Retrieves a product by its unique identifier
    /// </summary>
    /// <param name="id">The unique identifier of the product</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The product if found, null otherwise</returns>
    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    /// <summary>
    /// Retrieves all products with pagination
    /// </summary>
    /// <param name="page">Page number (1-based)</param>
    /// <param name="size">Number of items per page</param>
    /// <param name="orderBy">Ordering criteria</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A paginated list of products</returns>
    public async Task<PaginatedList<Product>> GetAllAsync(int page, int size, string? orderBy = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Products.AsQueryable();

        // Apply ordering if specified
        if (!string.IsNullOrEmpty(orderBy))
        {
            query = ApplyOrdering(query, orderBy);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling((double)totalCount / size);

        var products = await query
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return new PaginatedList<Product>
        {
            Data = products,
            CurrentPage = page,
            TotalPages = totalPages,
            TotalItems = totalCount
        };
    }

    /// <summary>
    /// Updates an existing product in the database
    /// </summary>
    /// <param name="product">The product to update</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated product</returns>
    public async Task<Product> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync(cancellationToken);
        return product;
    }

    /// <summary>
    /// Deletes a product from the database
    /// </summary>
    /// <param name="id">The unique identifier of the product to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if the product was deleted, false if not found</returns>
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await GetByIdAsync(id, cancellationToken);
        if (product == null)
            return false;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <summary>
    /// Gets all product categories
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of unique categories</returns>
    public async Task<IEnumerable<string>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .Select(p => p.Category)
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Retrieves products by category with pagination
    /// </summary>
    /// <param name="category">The category to filter by</param>
    /// <param name="page">Page number (1-based)</param>
    /// <param name="size">Number of items per page</param>
    /// <param name="orderBy">Ordering criteria</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A paginated list of products in the specified category</returns>
    public async Task<PaginatedList<Product>> GetByCategoryAsync(string category, int page, int size, string? orderBy = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Products.Where(p => p.Category == category);

        // Apply ordering if specified
        if (!string.IsNullOrEmpty(orderBy))
        {
            query = ApplyOrdering(query, orderBy);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling((double)totalCount / size);

        var products = await query
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return new PaginatedList<Product>
        {
            Data = products,
            CurrentPage = page,
            TotalPages = totalPages,
            TotalItems = totalCount
        };
    }

    /// <summary>
    /// Applies ordering to the query based on the orderBy parameter
    /// </summary>
    private static IQueryable<Product> ApplyOrdering(IQueryable<Product> query, string orderBy)
    {
        // Simple ordering implementation - can be enhanced for more complex scenarios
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
                "title" => isDescending ? query.OrderByDescending(p => p.Title) : query.OrderBy(p => p.Title),
                "price" => isDescending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
                "category" => isDescending ? query.OrderByDescending(p => p.Category) : query.OrderBy(p => p.Category),
                "id" => isDescending ? query.OrderByDescending(p => p.Id) : query.OrderBy(p => p.Id),
                _ => query.OrderBy(p => p.Title) // Default ordering
            };
        }
        return query;
    }
}