using Microsoft.EntityFrameworkCore;
using Souqify.Application.DTOs.User;
using Souqify.Application.Interfaces;

namespace Souqify.Infrastructure.Queries
{
    public class UserQueries : IUserQueries
    {
        private readonly SouqifyDbContext _souqifyDbContext;

        public UserQueries(SouqifyDbContext souqifyDbContext)
        {
            _souqifyDbContext = souqifyDbContext;
        }

        public async Task<CustomerContactDto?> GetCustomerContactAsync(Guid userId)
        {
            return await _souqifyDbContext.Users.Where(u => u.Id == userId).Select(u => new CustomerContactDto
            {
                FirstName = u.FirstName,
                Email = u.Email!
            }).FirstOrDefaultAsync();
        }
    }
}
