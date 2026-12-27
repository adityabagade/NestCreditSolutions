namespace NestCreditSolutions.Application.Exceptions;

public sealed class NotFoundException : ApplicationExceptionBase
{
    public NotFoundException(
        string resourceName,
        object resourceId)
        : base(
            $"{resourceName} with identifier '{resourceId}' was not found.")
    {
    }
}