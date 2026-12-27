using Microsoft.Extensions.DependencyInjection;
using NestCreditSolutions.Application.Common.Interfaces;
using NestCreditSolutions.Infrastructure.Persistence.Repositories;

namespace NestCreditSolutions.Infrastructure.DependencyInjection;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services)
    {
        services.AddScoped<ILoanProductRepository, LoanProductRepository>();
        services.AddScoped<IContactMessageRepository, ContactMessageRepository>();
        services.AddScoped<ILeadRepository, LeadRepository>();

        return services;
    }
}