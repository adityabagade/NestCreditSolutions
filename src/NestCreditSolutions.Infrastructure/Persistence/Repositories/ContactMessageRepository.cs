using NestCreditSolutions.Application.Common.Interfaces;
using NestCreditSolutions.Domain.Entities;
using NestCreditSolutions.Infrastructure.Persistence.Context;
using System.Threading;
using System.Threading.Tasks;

namespace NestCreditSolutions.Infrastructure.Persistence.Repositories;

public sealed class ContactMessageRepository : IContactMessageRepository
{
    private readonly NestCreditSolutionsDbContext _context;

    public ContactMessageRepository(
        NestCreditSolutionsDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        ContactMessage contactMessage,
        CancellationToken cancellationToken = default)
    {
        await _context.ContactMessages.AddAsync(
            contactMessage,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }
}