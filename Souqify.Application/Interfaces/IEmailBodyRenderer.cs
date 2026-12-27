

using Souqify.Domain.Entities;

namespace Souqify.Application.Interfaces
{
    public interface IEmailBodyRenderer
    {
        Task<string> OrderConfirmationAsync(Order order,string firstName);
        Task<string> ResetPasswordAsync(string firstName, string link, int time);
    }
}
