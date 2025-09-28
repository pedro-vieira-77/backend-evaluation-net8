using AutoMapper;
using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Application.Sales.CreateSale;

/// <summary>
/// Profile for mapping between Sale entity and CreateSale commands/results
/// </summary>
public class CreateSaleProfile : Profile
{
    /// <summary>
    /// Initializes the mappings for CreateSale operation
    /// </summary>
    public CreateSaleProfile()
    {
        CreateMap<CreateSaleCommand, Sale>()
            .AfterMap((src, dest) =>
            {
                // Ensure status is set to Active for new sales
                dest.Activate();
            });

        CreateMap<CreateSaleItemCommand, SaleItem>()
            .AfterMap((src, dest) =>
            {
                // Apply business rules to calculate totals and discounts
                dest.ApplyBusinessRules();
            });

        CreateMap<Sale, CreateSaleResult>();
    }
}