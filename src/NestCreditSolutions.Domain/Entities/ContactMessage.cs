using NestCreditSolutions.Domain.Common;
using System;

namespace NestCreditSolutions.Domain.Entities;

public class ContactMessage : Entity
{
    public string Name { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string PhoneNumber { get; private set; } = string.Empty;

    public string Subject { get; private set; } = string.Empty;

    public string Message { get; private set; } = string.Empty;

    public string City { get; private set; } = string.Empty;

    public string Area { get; private set; } = string.Empty;

    public bool IsRead { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private ContactMessage()
    {
    }

    public ContactMessage(
    string name,
    string email,
    string phoneNumber,
    string subject,
    string message,
    string city,
    string area)
    {
        Name = name;
        Email = email;
        PhoneNumber = phoneNumber;
        Subject = subject;
        Message = message;
        City = city;
        Area = area;
        IsRead = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkAsRead()
    {
        IsRead = true;
    }
}