using Microsoft.EntityFrameworkCore;
using NestCreditSolutions.Domain.Entities;

namespace NestCreditSolutions.Infrastructure.Persistence.Context;

public class NestCreditSolutionsDbContext : DbContext
{
    public NestCreditSolutionsDbContext(
        DbContextOptions<NestCreditSolutionsDbContext> options)
        : base(options)
    {
    }

    public DbSet<LoanProduct> LoanProducts => Set<LoanProduct>();

    public DbSet<Lead> Leads => Set<Lead>();

    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(NestCreditSolutionsDbContext).Assembly);
    }
}
