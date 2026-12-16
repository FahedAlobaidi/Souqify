

using Hangfire;
using Souqify.Application.Interfaces;
using Souqify.Infrastructure.BackgroundJobs.EmailJobs;

namespace Souqify.Infrastructure.Email
{
    public class HangfireEmailQueue : IEmailQueue
    {
        private readonly IBackgroundJobClient _backgroundJobClient;

        public HangfireEmailQueue(IBackgroundJobClient backgroundJobClient)
        {
            _backgroundJobClient = backgroundJobClient;
        }

        public void Enqueue(Guid emailId)
        {
            //CancellationToken.None is only a placeholder: Hangfire stores it as null and gives the job
            //its own token when it runs (it fires when the app shuts down)
            _backgroundJobClient.Enqueue<IEmailJob>(job=>job.SendOneAsync(emailId, CancellationToken.None));
        }
    }
}
