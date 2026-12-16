

using Microsoft.EntityFrameworkCore;
using Souqify.Application.Interfaces;
using Souqify.Domain.Entities;
using Souqify.Domain.Entities.Enums;

namespace Souqify.Infrastructure.Repositories
{
    public class EmailRepository : IEmailRepository
    {
        private readonly SouqifyDbContext _souqifyDbContext;

        public EmailRepository(SouqifyDbContext souqifyDbContext)
        {
            _souqifyDbContext = souqifyDbContext;
        }

        public async Task<List<OutboxEmail>> GetPendingEmailsAsync(int batchSize,int sendingTimeoutMinutes, CancellationToken cancellationToken)
        {
            var claimedBefore= DateTime.UtcNow.AddMinutes(-sendingTimeoutMinutes);

            return await _souqifyDbContext.OutboxEmails.Where(e => e.Status == EmailStatus.Pending || (e.Status == EmailStatus.Sending && (e.ClaimedAt < claimedBefore))).OrderBy(e => e.CreatedAt).Take(batchSize).ToListAsync(cancellationToken);
        }

        //only a Pending row: null means "doesn't exist" or "already taken / Sent / Failed", nothing to do.
        //stuck Sending rows are left to the every-minute job (GetPendingEmailsAsync).
        //tracked on purpose: the job changes Status on this row and saves it
        public async Task<OutboxEmail?> GetPendingEmailByIdAsync(Guid emailId, CancellationToken cancellationToken)
        {
            return await _souqifyDbContext.OutboxEmails.FirstOrDefaultAsync(e => e.Id == emailId && e.Status == EmailStatus.Pending, cancellationToken);
        }

        //adds the row WITHOUT saving. The caller's save (e.g. the order's) writes it in the same save as the order,
        //because all repositories in one request share the same DbContext. Both are saved, or neither is
        public void AddEmail(OutboxEmail outboxEmail)
        {
            _souqifyDbContext.OutboxEmails.Add(outboxEmail);
        }

        public void DetachEmailRow(OutboxEmail outboxEmail)
        {
            _souqifyDbContext.Entry(outboxEmail).State = EntityState.Detached; 
        }

        //no CancellationToken on purpose: a status save (Sending, Sent, Failed) must finish even when the app is shutting down
        public async Task<bool> SaveChangesAsync()
        {
            return await _souqifyDbContext.SaveChangesAsync() > 0;
        }
    }
}
