
namespace Souqify.Application.Options
{
    //settings for the job that sends the waiting rows in OutboxEmails
    public class EmailOutboxOptions
    {
        public const string SectionName = "EmailOutbox";

        public bool Enabled { get; set; }

        //cron, "* * * * *" = every minute
        public string Schedule { get; set; } = null!;

        //how many Pending rows one run takes
        public int BatchSize { get; set; }

        //after this many failed tries the row becomes Failed and is not tried again
        public int MaxTryCount { get; set; }

        //a row still Sending this many minutes after its ClaimedAt was left by a run that died
        //(app stopped mid-send), so the job takes it again. Keep it far above one send (SMTP timeout 10 s)
        public int SendingTimeoutMinutes { get; set; }
    }
}
