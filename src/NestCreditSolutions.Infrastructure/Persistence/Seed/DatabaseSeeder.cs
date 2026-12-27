using Microsoft.EntityFrameworkCore;
using NestCreditSolutions.Domain.Entities;
using NestCreditSolutions.Infrastructure.Persistence.Context;

namespace NestCreditSolutions.Infrastructure.Persistence.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        NestCreditSolutionsDbContext context,
        CancellationToken cancellationToken = default)
    {
        var hasLoanProducts = await context.LoanProducts.AnyAsync();

        if (hasLoanProducts)
        {
            return;
        }

        var loanProducts = new List<LoanProduct>
        {
            new(
                "Home Loan",
                "home-loan",
                "Flexible home loan solutions for purchasing or constructing your dream home.",
                "Nest Credit Solutions helps you explore suitable home loan options from lending partners based on your eligibility, requirements and financial profile.",
                1),

            new(
                "Loan Against Property",
                "loan-against-property",
                "Unlock the value of your residential or commercial property.",
                "Use the value of an eligible property to access funds for business expansion, personal requirements, education, debt consolidation and other permitted financial needs.",
                2),

            new(
                "Car Loan",
                "car-loan",
                "Finance your new or used car with suitable loan options.",
                "Explore vehicle financing options designed to help you purchase a new or pre-owned car with suitable repayment structures.",
                3),

            new(
                "Business Loan",
                "business-loan",
                "Funding solutions to support your business growth.",
                "Explore business financing options for working capital, expansion, equipment purchases and other eligible business requirements.",
                4),

            new(
                "Personal Loan",
                "personal-loan",
                "Personal financing for your planned and unexpected needs.",
                "Explore unsecured personal loan options for eligible requirements such as medical expenses, education, travel, family needs and debt consolidation.",
                5),

            new(
                "Mortgage Loan",
                "mortgage-loan",
                "Property-backed financing for eligible financial requirements.",
                "Explore mortgage-backed financing solutions based on property eligibility, borrower profile and lending partner requirements.",
                6),

            new(
                "Loan Against Securities",
                "loan-against-securities",
                "Access liquidity against eligible financial securities.",
                "Explore financing options against eligible securities, subject to lender policies, security eligibility and applicable regulatory requirements.",
                7),

            new(
                "Machinery & Equipment Finance",
                "machinery-equipment-finance",
                "Financing solutions for business machinery and equipment.",
                "Explore financing options for eligible machinery, equipment and business assets to support expansion, modernization and operational requirements.",
                8),

            new(
                "Commercial Property Loan",
                "commercial-property-loan",
                "Financing solutions for eligible commercial property requirements.",
                "Explore financing options for purchasing, constructing or developing eligible commercial properties, subject to lender criteria.",
                9),

            new(
                "Balance Transfer",
                "balance-transfer",
                "Explore options to transfer an existing eligible loan.",
                "Explore balance transfer opportunities that may help eligible borrowers move an existing loan to another lending partner based on applicable terms and eligibility.",
                10),

            new(
                "Top-Up Loan",
                "top-up-loan",
                "Additional financing options for eligible existing borrowers.",
                "Explore additional financing options that may be available to eligible borrowers with an existing loan, subject to lender policies and eligibility.",
                11)
        };

        await context.LoanProducts.AddRangeAsync(loanProducts);

        await context.SaveChangesAsync();
    }
}