using NestCreditSolutions.Application.Common.Interfaces;
using NestCreditSolutions.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace NestCreditSolutions.Application.Features.Contact;

public sealed class ContactMessageService : IContactMessageService
{
    private readonly IContactMessageRepository _repository;

    public ContactMessageService(
        IContactMessageRepository repository)
    {
        _repository = repository;
    }

    public async Task SubmitContactMessageAsync(
    string name,
    string email,
    string phoneNumber,
    string subject,
    string message,
    string city,
    string area,
    CancellationToken cancellationToken = default)
    {
        var contactMessage = new ContactMessage(
            name,
            email,
            phoneNumber,
            subject,
            message,
            city,
            area);

        await _repository.AddAsync(
            contactMessage,
            cancellationToken);
    }
}