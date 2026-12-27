using NestCreditSolutions.Application.Common.Interfaces;
using NestCreditSolutions.Application.Exceptions;
using NestCreditSolutions.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace NestCreditSolutions.Application.Features.Leads;

public sealed class LeadService : ILeadService
{
    private readonly ILeadRepository _repository;

    public LeadService(
        ILeadRepository repository)
    {
        _repository = repository;
    }

    public async Task SubmitLeadAsync(
        string fullName,
        string email,
        string phoneNumber,
        string loanType,
        decimal? requestedAmount,
        string city,
        string area,
        string message,
        CancellationToken cancellationToken = default)
    {
        fullName = NormalizeRequired(
            fullName,
            "Full name",
            150);

        email = NormalizeRequired(
            email,
            "Email address",
            254);

        phoneNumber = NormalizeRequired(
            phoneNumber,
            "Phone number",
            20);

        loanType = NormalizeRequired(
            loanType,
            "Loan type",
            100);

        city = NormalizeRequired(
            city,
            "City",
            100);

        area = NormalizeRequired(
            area,
            "Area or locality",
            150);

        message = NormalizeRequired(
            message,
            "Message",
            2000);

        if (requestedAmount.HasValue &&
            requestedAmount.Value <= 0)
        {
            throw new ValidationException(
                "Requested loan amount must be greater than zero.");
        }

        var lead = new Lead(
            fullName,
            email,
            phoneNumber,
            loanType,
            requestedAmount,
            city,
            area,
            message);

        await _repository.AddAsync(
            lead,
            cancellationToken);
    }

    private static string NormalizeRequired(
        string? value,
        string fieldName,
        int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ValidationException(
                $"{fieldName} is required.");
        }

        var normalizedValue = value.Trim();

        if (normalizedValue.Length > maxLength)
        {
            throw new ValidationException(
                $"{fieldName} cannot exceed {maxLength} characters.");
        }

        return normalizedValue;
    }
}