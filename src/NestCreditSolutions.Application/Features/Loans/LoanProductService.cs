using NestCreditSolutions.Application.Common.Interfaces;
using NestCreditSolutions.Application.DTOs;
using System.Threading;
using System.Threading.Tasks;

namespace NestCreditSolutions.Application.Features.Loans;

public sealed class LoanProductService : ILoanProductService
{
    private readonly ILoanProductRepository _repository;

    public LoanProductService(
        ILoanProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<LoanProductDto>> GetActiveAsync(
        CancellationToken cancellationToken = default)
    {
        var products = await _repository.GetActiveAsync(
            cancellationToken);

        return products
            .Select(MapToDto)
            .ToList();
    }

    public async Task<LoanProductDto?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        var product = await _repository.GetBySlugAsync(
            slug,
            cancellationToken);

        return product is null
            ? null
            : MapToDto(product);
    }

    private static LoanProductDto MapToDto(
        Domain.Entities.LoanProduct product)
    {
        return new LoanProductDto(
            product.Id,
            product.Name,
            product.Slug,
            product.ShortDescription,
            product.Description,
            product.IsActive,
            product.DisplayOrder);
    }
}