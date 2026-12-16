

namespace Souqify.Domain.Entities.Enums
{
    public enum EmailStatus
    {
        Pending,  //waiting to be sent
        Sending,  //a job run claimed it
        Sent,
        Failed    //reached the try limit, not tried again
    }
}
