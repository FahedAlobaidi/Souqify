using Souqify.Application.DTOs.User;

namespace Souqify.Application.Interfaces
{
    public interface IUserQueries
    {
        public Task<CustomerContactDto?> GetCustomerContactAsync(Guid userId);
    }
}
