

using Souqify.Domain.Entities;

namespace Souqify.Application.Interfaces
{
    public interface IEmailBodyRenderer
    {
        public Task<string> OrderConfirmationAsync(Order order,string firstName);
    }
}
