using NestCreditSolutions.Domain.Common;
using System;

namespace NestCreditSolutions.Domain.Entities;

public class LoanProduct : Entity
{
    public string Name { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public string ShortDescription { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public bool IsActive { get; private set; }

    public int DisplayOrder { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? UpdatedAt { get; private set; }

    private LoanProduct()
    {
    }

    public LoanProduct(
        string name,
        string slug,
        string shortDescription,
        string description,
        int displayOrder)
    {
        Name = name;
        Slug = slug;
        ShortDescription = shortDescription;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(
        string name,
        string slug,
        string shortDescription,
        string description,
        int displayOrder)
    {
        Name = name;
        Slug = slug;
        ShortDescription = shortDescription;
        Description = description;
        DisplayOrder = displayOrder;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}