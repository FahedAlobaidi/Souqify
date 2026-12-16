using Souqify.Application.Interfaces;

namespace SouqifyTests.Fakes
{
    //Hangfire is off in the tests, so the real HangfireEmailQueue can't be built (it needs IBackgroundJobClient).
    //This fake sends nothing. It only remembers which email ids were queued, so a test can check them.
    public class FakeEmailQueue : IEmailQueue
    {
        public List<Guid> QueuedEmailIds { get; } = new List<Guid>();

        public void Enqueue(Guid emailId)
        {
            QueuedEmailIds.Add(emailId);
        }
    }
}
