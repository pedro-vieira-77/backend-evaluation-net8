using AutoMapper;
using Ambev.DeveloperEvaluation.Application.Products.GetProduct;
using Ambev.DeveloperEvaluation.WebApi.Features.Products.GetProduct;
using Ambev.DeveloperEvaluation.Domain.Entities;

var config = new MapperConfiguration(cfg =>
{
    cfg.AddProfile<Ambev.DeveloperEvaluation.WebApi.Mappings.ProductMappingProfile>();
    cfg.AddProfile<GetProductProfile>();
});

var mapper = config.CreateMapper();

// Test Product to GetProductResult mapping
var product = new Product
{
    Id = Guid.NewGuid(),
    Title = "Test Product",
    Price = 99.99m,
    Description = "Test Description",
    Category = "Test Category",
    Image = "test.jpg"
};

var result = mapper.Map<GetProductResult>(product);
Console.WriteLine($"Product ID: {product.Id}");
Console.WriteLine($"Result ID: {result.Id}");

// Test GetProductResult to GetProductResponse mapping
var response = mapper.Map<GetProductResponse>(result);
Console.WriteLine($"Response ID: {response.Id}");