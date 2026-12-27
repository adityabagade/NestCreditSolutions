using Microsoft.Extensions.DependencyInjection;
using NestCreditSolutions.Application.Common.Interfaces;
using NestCreditSolutions.Application.Features.Contact;
using NestCreditSolutions.Application.Features.Leads;
using NestCreditSolutions.Application.Features.Loans;

namespace NestCreditSolutions.Application.Common.DependencyInjection;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<ILoanProductService, LoanProductService>();

        services.AddScoped<
            IContactMessageService,
            ContactMessageService>();

        services.AddScoped<
            ILeadService,
            LeadService>();

        return services;
    }
}