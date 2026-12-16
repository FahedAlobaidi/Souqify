using Souqify.Domain.Entities.Enums;

namespace Souqify.Domain.Entities
{
    public class OutboxEmail
    {
        public Guid Id { get; set; }

        //filled for order emails, null for sign-up and password reset emails
        public Guid? OrderId { get; set; }

        //the email
        public required string ToEmail { get; set; } = null!;
        public required string Subject { get; set; } = null!;
        public required string Body { get; set; } = null!;

        //sending state
        public EmailStatus Status { get; set; } = EmailStatus.Pending;
        public int TryCount { get; set; }
        public string? LastError { get; set; }

        //when
        public DateTime CreatedAt { get; set; }

        //when a job run last set this row to Sending (the claim). Null until the first claim.
        //a row still Sending long after this was left by a run that died, so the job can take it again
        public DateTime? ClaimedAt { get; set; }

        public DateTime? SentAt { get; set; }

        public uint RowVersion { get; set; }
    }
}
