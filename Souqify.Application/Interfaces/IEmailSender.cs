

using Souqify.Domain.Entities;

namespace Souqify.Application.Interfaces
{
    public interface IEmailSender
    {
        Task SendEmailAsync(OutboxEmail outboxEmail);
    }
}
