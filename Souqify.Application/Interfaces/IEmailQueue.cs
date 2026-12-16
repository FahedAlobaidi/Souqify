

namespace Souqify.Application.Interfaces
{
    public interface IEmailQueue
    {
        void Enqueue(Guid emailId);
    }
}
