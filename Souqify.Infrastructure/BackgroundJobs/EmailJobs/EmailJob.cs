

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Souqify.Application.Interfaces;
using Souqify.Application.Options;
using Souqify.Domain.Entities.Enums;
using Souqify.Domain.Entities;

namespace Souqify.Infrastructure.BackgroundJobs.EmailJobs
{
    public class EmailJob : IEmailJob
    {
        private readonly IEmailRepository _emailRepository;
        private readonly IEmailSender _emailSender;
        private readonly EmailOutboxOptions _emailOptions;

        public EmailJob(IEmailRepository emailRepository,IEmailSender emailSender, IOptions<EmailOutboxOptions> emailOptions)
        {
            _emailRepository = emailRepository;
            _emailSender = emailSender;
            _emailOptions = emailOptions.Value;
        }

        public async Task RunAsync(int batchSize,CancellationToken cancellationToken)
        {
            var pendingEmails = await _emailRepository.GetPendingEmailsAsync(batchSize, _emailOptions.SendingTimeoutMinutes, cancellationToken);

            if (pendingEmails.IsNullOrEmpty())
                return;

            foreach(var email in pendingEmails)
            {
                cancellationToken.ThrowIfCancellationRequested();

                await ProcessEmailAsync(email);
            }
        }

        public async Task SendOneAsync(Guid emailId, CancellationToken cancellationToken)
        {
            var emailRow = await _emailRepository.GetPendingEmailByIdAsync(emailId, cancellationToken);

            if (emailRow == null)
                return;
            await ProcessEmailAsync(emailRow);
        }

        private async Task ProcessEmailAsync(OutboxEmail emailRow)
        {

            try
            {
                emailRow.Status = EmailStatus.Sending;
                    emailRow.ClaimedAt = DateTime.UtcNow;

                await _emailRepository.SaveChangesAsync();
            }
            catch(DbUpdateConcurrencyException)
            {
                _emailRepository.DetachEmailRow(emailRow);

                return;
            }

            try
            {
                await _emailSender.SendEmailAsync(emailRow);

                emailRow.SentAt = DateTime.UtcNow;
                emailRow.Status = EmailStatus.Sent;

                await _emailRepository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                emailRow.TryCount++;
                if (emailRow.TryCount >= _emailOptions.MaxTryCount)
                {
                    emailRow.Status = EmailStatus.Failed;
                }
                else
                {
                    emailRow.Status = EmailStatus.Pending;
                }

                emailRow.LastError = ex.Message;

                await _emailRepository.SaveChangesAsync();
            }
        }
    }
}
