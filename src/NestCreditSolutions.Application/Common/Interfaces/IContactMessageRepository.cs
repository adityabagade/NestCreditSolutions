using NestCreditSolutions.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace NestCreditSolutions.Application.Common.Interfaces;

public interface IContactMessageRepository
{
    Task AddAsync(
        ContactMessage contactMessage,
        CancellationToken cancellationToken = default);
}