namespace NestCreditSolutions.Application.Exceptions;

public sealed class ValidationException : ApplicationExceptionBase
{
    public ValidationException(
        string message)
        : base(message)
    {
    }
}