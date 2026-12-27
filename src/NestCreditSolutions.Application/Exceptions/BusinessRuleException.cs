namespace NestCreditSolutions.Application.Exceptions;

public sealed class BusinessRuleException : ApplicationExceptionBase
{
    public BusinessRuleException(
        string message)
        : base(message)
    {
    }
}