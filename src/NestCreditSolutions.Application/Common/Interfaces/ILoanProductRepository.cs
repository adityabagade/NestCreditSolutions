using NestCreditSolutions.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace NestCreditSolutions.Application.Common.Interfaces;

public interface ILoanProductRepository
{
    Task<IReadOnlyList<LoanProduct>> GetActiveAsync(
        CancellationToken cancellationToken = default);

    Task<LoanProduct?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);
}