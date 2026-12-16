

using Hangfire;

namespace Souqify.Infrastructure.BackgroundJobs.EmailJobs
{
    public interface IEmailJob
    {
        [AutomaticRetry(Attempts = 0)]
        Task RunAsync(int batchSize, CancellationToken cancellationToken);
        [AutomaticRetry(Attempts = 0)]
        Task SendOneAsync(Guid emailId, CancellationToken cancellationToken);
    }
}
