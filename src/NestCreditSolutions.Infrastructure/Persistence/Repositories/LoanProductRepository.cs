using Microsoft.EntityFrameworkCore;
using NestCreditSolutions.Application.Common.Interfaces;
using NestCreditSolutions.Domain.Entities;
using NestCreditSolutions.Infrastructure.Persistence.Context;
using System.Threading;
using System.Threading.Tasks;

namespace NestCreditSolutions.Infrastructure.Persistence.Repositories;

public class LoanProductRepository : ILoanProductRepository
{
    private readonly NestCreditSolutionsDbContext _context;

    public LoanProductRepository(
        NestCreditSolutionsDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<LoanProduct>> GetActiveAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.LoanProducts
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync(cancellationToken);
    }

    public async Task<LoanProduct?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        return await _context.LoanProducts
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Slug == slug && x.IsActive,
                cancellationToken);
    }
}