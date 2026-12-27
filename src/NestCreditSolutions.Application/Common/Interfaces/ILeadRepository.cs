using NestCreditSolutions.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace NestCreditSolutions.Application.Common.Interfaces;

public interface ILeadRepository
{
    Task AddAsync(
        Lead lead,
        CancellationToken cancellationToken = default);
}