using NestCreditSolutions.Application.Common.Interfaces;
using NestCreditSolutions.Domain.Entities;
using NestCreditSolutions.Infrastructure.Persistence.Context;
using System.Threading;
using System.Threading.Tasks;

namespace NestCreditSolutions.Infrastructure.Persistence.Repositories;

public sealed class LeadRepository : ILeadRepository
{
    private readonly NestCreditSolutionsDbContext _context;

    public LeadRepository(
        NestCreditSolutionsDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        Lead lead,
        CancellationToken cancellationToken = default)
    {
        await _context.Leads.AddAsync(
            lead,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }
}