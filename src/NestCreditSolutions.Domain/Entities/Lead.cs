using NestCreditSolutions.Domain.Common;
using System;

namespace NestCreditSolutions.Domain.Entities;

public class Lead : Entity
{
    public string FullName { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string PhoneNumber { get; private set; } = string.Empty;

    public string LoanType { get; private set; } = string.Empty;

    public decimal? RequestedAmount { get; private set; }

    public string City { get; private set; } = string.Empty;

    public string Area { get; private set; } = string.Empty;

    public string Message { get; private set; } = string.Empty;

    public string Status { get; private set; } = string.Empty;

    public DateTime CreatedAt { get; private set; }

    public DateTime? UpdatedAt { get; private set; }

    private Lead()
    {
    }

    public Lead(
        string fullName,
        string email,
        string phoneNumber,
        string loanType,
        decimal? requestedAmount,
        string city,
        string area,
        string message)
    {
        FullName = fullName;
        Email = email;
        PhoneNumber = phoneNumber;
        LoanType = loanType;
        RequestedAmount = requestedAmount;
        City = city;
        Area = area;
        Message = message;
        Status = "New";
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateStatus(string status)
    {
        Status = status;
        UpdatedAt = DateTime.UtcNow;
    }
}