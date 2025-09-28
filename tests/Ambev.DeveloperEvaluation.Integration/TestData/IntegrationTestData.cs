using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Bogus;

namespace Ambev.DeveloperEvaluation.Integration.TestData;

/// <summary>
/// Provides methods for generating test data for Integration tests using the Bogus library.
/// This class centralizes all integration test data generation to ensure consistency
/// across test cases and provide both valid and realistic data scenarios.
/// </summary>
public static class IntegrationTestData
{
    /// <summary>
    /// Configures the Faker to generate valid User entities.
    /// </summary>
    private static readonly Faker<User> validUserFaker = new Faker<User>()
        .RuleFor(u => u.Id, f => f.Random.Guid())
        .RuleFor(u => u.Username, f => f.Internet.UserName())
        .RuleFor(u => u.Email, f => f.Internet.Email())
        .RuleFor(u => u.Phone, f => "+5511" + f.Random.Replace("########"))
        .RuleFor(u => u.Password, f => f.Internet.Password(12, false, "", "Aa1!"))
        .RuleFor(u => u.Status, f => UserStatus.Active)
        .RuleFor(u => u.Role, f => UserRole.Customer);

    /// <summary>
    /// Configures the Faker to generate valid Product entities.
    /// </summary>
    private static readonly Faker<Product> validProductFaker = new Faker<Product>()
        .RuleFor(p => p.Id, f => f.Random.Guid())
        .RuleFor(p => p.Title, f => f.Commerce.ProductName())
        .RuleFor(p => p.Price, f => f.Random.Decimal(1, 1000))
        .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
        .RuleFor(p => p.Category, f => f.Commerce.Categories(1)[0])
        .RuleFor(p => p.Image, f => f.Image.PicsumUrl())
        .RuleFor(p => p.Rating, f => new ProductRating
        {
            Rate = f.Random.Decimal(1, 5),
            Count = f.Random.Int(1, 1000)
        });

    /// <summary>
    /// Configures the Faker to generate valid Cart entities.
    /// </summary>
    private static readonly Faker<Cart> validCartFaker = new Faker<Cart>()
        .RuleFor(c => c.Id, f => f.Random.Guid())
        .RuleFor(c => c.UserId, f => f.Random.Guid())
        .RuleFor(c => c.Date, f => f.Date.Recent(30))
        .RuleFor(c => c.Products, f => new List<CartItem>());

    /// <summary>
    /// Configures the Faker to generate valid CartItem entities.
    /// </summary>
    private static readonly Faker<CartItem> validCartItemFaker = new Faker<CartItem>()
        .RuleFor(ci => ci.Id, f => f.Random.Guid())
        .RuleFor(ci => ci.ProductId, f => f.Random.Guid())
        .RuleFor(ci => ci.Quantity, f => f.Random.Int(1, 10));

    /// <summary>
    /// Configures the Faker to generate valid Sale entities.
    /// </summary>
    private static readonly Faker<Sale> validSaleFaker = new Faker<Sale>()
        .RuleFor(s => s.Id, f => f.Random.Guid())
        .RuleFor(s => s.SaleNumber, f => $"SALE-{f.Random.AlphaNumeric(8).ToUpper()}")
        .RuleFor(s => s.SaleDate, f => f.Date.Recent(30))
        .RuleFor(s => s.Customer, f => f.Person.FullName)
        .RuleFor(s => s.Branch, f => f.Address.City())
        .RuleFor(s => s.Status, f => SaleStatus.Active)
        .RuleFor(s => s.CreatedAt, f => f.Date.Recent(30))
        .RuleFor(s => s.UpdatedAt, f => f.Random.Bool() ? f.Date.Recent(15) : null)
        .RuleFor(s => s.Items, f => new List<SaleItem>());

    /// <summary>
    /// Configures the Faker to generate valid SaleItem entities.
    /// </summary>
    private static readonly Faker<SaleItem> validSaleItemFaker = new Faker<SaleItem>()
        .RuleFor(si => si.Id, f => f.Random.Guid())
        .RuleFor(si => si.ProductId, f => "PROD" + f.Random.String2(3, "0123456789"))
        .RuleFor(si => si.ProductName, f => f.Commerce.ProductName())
        .RuleFor(si => si.Quantity, f => f.Random.Int(1, 20))
        .RuleFor(si => si.UnitPrice, f => f.Random.Decimal(1, 1000))
        .RuleFor(si => si.Discount, (f, si) => CalculateValidDiscount(si.Quantity, si.UnitPrice))
        .RuleFor(si => si.TotalAmount, (f, si) => (si.UnitPrice * si.Quantity) - si.Discount);

    #region User Methods

    /// <summary>
    /// Generates a valid User entity with randomized data.
    /// </summary>
    /// <returns>A valid User entity with randomly generated data.</returns>
    public static User GenerateValidUser()
    {
        return validUserFaker.Generate();
    }

    /// <summary>
    /// Generates multiple valid User entities.
    /// </summary>
    /// <param name="count">Number of users to generate</param>
    /// <returns>A list of valid User entities</returns>
    public static List<User> GenerateValidUsers(int count)
    {
        return validUserFaker.Generate(count);
    }

    /// <summary>
    /// Generates a User with specific email for predictable testing.
    /// </summary>
    /// <param name="email">Specific email address</param>
    /// <returns>A User with the specified email</returns>
    public static User GenerateUserWithEmail(string email)
    {
        var user = validUserFaker.Generate();
        user.Email = email;
        return user;
    }

    /// <summary>
    /// Generates a User with specific username for predictable testing.
    /// </summary>
    /// <param name="username">Specific username</param>
    /// <returns>A User with the specified username</returns>
    public static User GenerateUserWithUsername(string username)
    {
        var user = validUserFaker.Generate();
        user.Username = username;
        return user;
    }

    #endregion

    #region Product Methods

    /// <summary>
    /// Generates a valid Product entity with randomized data.
    /// </summary>
    /// <returns>A valid Product entity with randomly generated data.</returns>
    public static Product GenerateValidProduct()
    {
        return validProductFaker.Generate();
    }

    /// <summary>
    /// Generates multiple valid Product entities.
    /// </summary>
    /// <param name="count">Number of products to generate</param>
    /// <returns>A list of valid Product entities</returns>
    public static List<Product> GenerateValidProducts(int count)
    {
        return validProductFaker.Generate(count);
    }

    /// <summary>
    /// Generates a Product with specific price for predictable testing.
    /// </summary>
    /// <param name="price">Specific price</param>
    /// <returns>A Product with the specified price</returns>
    public static Product GenerateProductWithPrice(decimal price)
    {
        var product = validProductFaker.Generate();
        product.Price = price;
        return product;
    }

    /// <summary>
    /// Generates a Product with specific title for predictable testing.
    /// </summary>
    /// <param name="title">Specific title</param>
    /// <returns>A Product with the specified title</returns>
    public static Product GenerateProductWithTitle(string title)
    {
        var product = validProductFaker.Generate();
        product.Title = title;
        return product;
    }

    #endregion

    #region Cart Methods

    /// <summary>
    /// Generates a valid Cart entity with randomized data.
    /// </summary>
    /// <returns>A valid Cart entity with randomly generated data.</returns>
    public static Cart GenerateValidCart()
    {
        return validCartFaker.Generate();
    }

    /// <summary>
    /// Generates a Cart with specific UserId for predictable testing.
    /// </summary>
    /// <param name="userId">Specific user ID</param>
    /// <returns>A Cart with the specified user ID</returns>
    public static Cart GenerateCartForUser(Guid userId)
    {
        var cart = validCartFaker.Generate();
        cart.UserId = userId;
        return cart;
    }

    /// <summary>
    /// Generates a Cart with CartItems.
    /// </summary>
    /// <param name="itemCount">Number of items to add to cart</param>
    /// <returns>A Cart with the specified number of items</returns>
    public static Cart GenerateCartWithItems(int itemCount = 2)
    {
        var cart = validCartFaker.Generate();
        var items = validCartItemFaker.Generate(itemCount);
        foreach (var item in items)
        {
            item.CartId = cart.Id;
            cart.Products.Add(item);
        }
        return cart;
    }

    /// <summary>
    /// Generates a valid CartItem entity with randomized data.
    /// </summary>
    /// <returns>A valid CartItem entity with randomly generated data.</returns>
    public static CartItem GenerateValidCartItem()
    {
        return validCartItemFaker.Generate();
    }

    /// <summary>
    /// Generates a CartItem for a specific product with specified quantity.
    /// </summary>
    /// <param name="productId">The product ID</param>
    /// <param name="quantity">The quantity</param>
    /// <returns>A CartItem for the specified product</returns>
    public static CartItem GenerateCartItemForProduct(Guid productId, int quantity)
    {
        var cartItem = validCartItemFaker.Generate();
        cartItem.ProductId = productId;
        cartItem.Quantity = quantity;
        return cartItem;
    }

    #endregion

    #region Sale Methods

    /// <summary>
    /// Generates a valid Sale entity with randomized data.
    /// </summary>
    /// <returns>A valid Sale entity with randomly generated data.</returns>
    public static Sale GenerateValidSale()
    {
        return validSaleFaker.Generate();
    }

    /// <summary>
    /// Generates multiple valid Sale entities.
    /// </summary>
    /// <param name="count">Number of sales to generate</param>
    /// <returns>A list of valid Sale entities</returns>
    public static List<Sale> GenerateValidSales(int count)
    {
        return validSaleFaker.Generate(count);
    }

    /// <summary>
    /// Generates a Sale with specific sale number for predictable testing.
    /// </summary>
    /// <param name="saleNumber">Specific sale number</param>
    /// <returns>A Sale with the specified sale number</returns>
    public static Sale GenerateSaleWithNumber(string saleNumber)
    {
        var sale = validSaleFaker.Generate();
        sale.SaleNumber = saleNumber;
        return sale;
    }

    /// <summary>
    /// Generates a Sale with specific customer for predictable testing.
    /// </summary>
    /// <param name="customer">Specific customer name</param>
    /// <returns>A Sale with the specified customer</returns>
    public static Sale GenerateSaleForCustomer(string customer)
    {
        var sale = validSaleFaker.Generate();
        sale.Customer = customer;
        return sale;
    }

    /// <summary>
    /// Generates a Sale with SaleItems.
    /// </summary>
    /// <param name="itemCount">Number of items to add to sale</param>
    /// <returns>A Sale with the specified number of items</returns>
    public static Sale GenerateSaleWithItems(int itemCount = 2)
    {
        var sale = validSaleFaker.Generate();
        var items = validSaleItemFaker.Generate(itemCount);
        foreach (var item in items)
        {
            item.SaleId = sale.Id;
            sale.Items.Add(item);
        }
        sale.CalculateTotal();
        return sale;
    }

    /// <summary>
    /// Generates a valid SaleItem entity with randomized data.
    /// </summary>
    /// <returns>A valid SaleItem entity with randomly generated data.</returns>
    public static SaleItem GenerateValidSaleItem()
    {
        return validSaleItemFaker.Generate();
    }

    /// <summary>
    /// Generates multiple valid SaleItem entities.
    /// </summary>
    /// <param name="count">Number of sale items to generate</param>
    /// <returns>A list of valid SaleItem entities</returns>
    public static List<SaleItem> GenerateValidSaleItems(int count)
    {
        return validSaleItemFaker.Generate(count);
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Calculates a valid discount based on quantity business rules.
    /// </summary>
    /// <param name="quantity">Item quantity</param>
    /// <param name="unitPrice">Unit price</param>
    /// <returns>Valid discount amount</returns>
    private static decimal CalculateValidDiscount(int quantity, decimal unitPrice)
    {
        var totalBeforeDiscount = quantity * unitPrice;

        // Apply business rules for quantity-based discounts
        if (quantity >= 10 && quantity < 20)
            return totalBeforeDiscount * 0.10m; // 10% discount
        else if (quantity >= 4 && quantity < 10)
            return totalBeforeDiscount * 0.05m; // 5% discount

        return 0; // No discount for quantities < 4 or >= 20
    }

    /// <summary>
    /// Generates a unique identifier with a prefix for test isolation.
    /// </summary>
    /// <param name="prefix">Prefix for the identifier</param>
    /// <returns>Unique identifier string</returns>
    public static string GenerateUniqueIdentifier(string prefix = "TEST")
    {
        return $"{prefix}-{DateTime.Now.Ticks}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
    }

    #endregion
}