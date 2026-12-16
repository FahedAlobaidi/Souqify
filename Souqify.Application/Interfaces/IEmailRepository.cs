

using Souqify.Domain.Entities;

namespace Souqify.Application.Interfaces
{
    public interface IEmailRepository
    {
        void AddEmail(OutboxEmail outboxEmail);
        Task<List<OutboxEmail>> GetPendingEmailsAsync(int batchSize, int sendingTimeoutMinutes, CancellationToken cancellationToken);
        Task<OutboxEmail?> GetPendingEmailByIdAsync(Guid emailId, CancellationToken cancellationToken);
        void DetachEmailRow(OutboxEmail outboxEmail);
        Task<bool> SaveChangesAsync();
    }
}
