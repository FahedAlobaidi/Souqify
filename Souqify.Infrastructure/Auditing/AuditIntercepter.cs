                                                                   

using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Souqify.Domain.Entities;
using Souqify.Infrastructure.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;

namespace Souqify.Infrastructure.Auditing
{
    public class AuditIntercepter : SaveChangesInterceptor
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private List<AuditEntry> _pendingEntry=new();
        private readonly ILogger<AuditIntercepter> _logger;

        public AuditIntercepter(IHttpContextAccessor httpContextAccessor,ILogger<AuditIntercepter> logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            if (eventData.Context is null)
            {
                return base.SavingChangesAsync(eventData, result, cancellationToken);
            }

            _pendingEntry = new List<AuditEntry>();

            var entries = eventData.Context.ChangeTracker
                .Entries()
                .Where(x => x.Entity is not AuditLog && (x.State == EntityState.Added || x.State == EntityState.Modified || x.State == EntityState.Deleted)).ToList();

            foreach(var entityEntry in entries)
            {
                var auditEntry = new AuditEntry
                {
                    Entry = entityEntry,
                    Action = (entityEntry.State).ToString(),
                    EntityName = entityEntry.Entity.GetType().Name,
                };

                foreach (var prop in entityEntry.Properties)
                {
                    switch (entityEntry.State)
                    {
                        case EntityState.Added:
                            if(IsSecretProperty(entityEntry,prop))
                            {
                                auditEntry.NewValues[prop.Metadata.Name] = "***";
                            }
                            else
                            {
                                auditEntry.NewValues[prop.Metadata.Name] = prop.CurrentValue;
                            }
                            
                            break;

                        case EntityState.Modified:
                            if (prop.IsModified && !Equals(prop.OriginalValue , prop.CurrentValue))
                            {
                                if (IsSecretProperty(entityEntry, prop))
                                {
                                    auditEntry.NewValues[prop.Metadata.Name] = "***";
                                    auditEntry.OldValues[prop.Metadata.Name] = "***";
                                }
                                else
                                {
                                    auditEntry.NewValues[prop.Metadata.Name] = prop.CurrentValue;
                                    auditEntry.OldValues[prop.Metadata.Name] = prop.OriginalValue;
                                }
                            }
                            break;

                        case EntityState.Deleted:
                            if(IsSecretProperty(entityEntry,prop))
                            {
                                auditEntry.OldValues[prop.Metadata.Name] = "***";
                            }
                            else
                            {
                                auditEntry.OldValues[prop.Metadata.Name] = prop.OriginalValue;
                            }
                            break;
                    }
                }
                _pendingEntry.Add(auditEntry);
            }
                

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private static bool IsSecretProperty(EntityEntry entityEntry, PropertyEntry prop)
        {
            var name = prop.Metadata.Name;

            if (entityEntry.Entity is ApplicationUser)
                return name == nameof(ApplicationUser.PasswordHash) || name == nameof(ApplicationUser.SecurityStamp);

            if (entityEntry.Entity is RefreshToken)
                return name == nameof(RefreshToken.Token) || name == nameof(RefreshToken.ReplacedByToken);

            if (entityEntry.Entity is OutboxEmail)
                return name == nameof(OutboxEmail.Body);

            return false;

            //first version, for the tokens and the email only:
            //return (entityEntry.Entity is RefreshToken || entityEntry.Entity is OutboxEmail) &&
            //    (prop.Metadata.Name == nameof(RefreshToken.Token)||prop.Metadata.Name==nameof(RefreshToken.ReplacedByToken) || prop.Metadata.Name==nameof(OutboxEmail.Body));
        }

        public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
        {

            if (eventData.Context is null || !_pendingEntry.Any())//checks if the list contains at least 1 item
            {
                return await base.SavedChangesAsync(eventData, result, cancellationToken);
            }

            var httpContext = _httpContextAccessor.HttpContext;
            var userIdClaim = httpContext?.User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            Guid? userId = Guid.TryParse(userIdClaim, out var parsed) ? parsed : null;
            var userEmail = httpContext?.User.FindFirstValue(JwtRegisteredClaimNames.Email);
            var ipAddress = httpContext?.Connection.RemoteIpAddress?.ToString();

            foreach(var item in _pendingEntry)
            {
                var entityId = item.Entry
                    .Properties
                    .FirstOrDefault(p => p.Metadata.IsPrimaryKey())
                    ?.CurrentValue?
                    .ToString();

                var auditLog = new AuditLog
                {
                    UserId = userId,
                    UserEmail = userEmail,
                    IpAddress = ipAddress,
                    Action = item.Action,
                    EntityName = item.EntityName,
                    EntityId = entityId,
                    NewValues = item.NewValues.Any() ? JsonSerializer.Serialize(item.NewValues) : null,
                    OldValues = item.OldValues.Any() ? JsonSerializer.Serialize(item.OldValues) : null,
                    Timestamp = DateTime.UtcNow,
                    Succeeded = true,
                    ErrorMessage = null
                };

                eventData.Context.Set<AuditLog>().Add(auditLog);
            }

            await eventData.Context.SaveChangesAsync();

            _pendingEntry.Clear();

            return result;
        }

        public override Task SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken cancellationToken = default)
        {
            if(eventData.Context is null)
            {
                return Task.CompletedTask;
            }

            var httpContext = _httpContextAccessor.HttpContext;
            var userEmail = httpContext?.User.FindFirstValue(JwtRegisteredClaimNames.Email);
            var ipAddress = httpContext?.Connection.RemoteIpAddress?.ToString();
            var userIdCliam= httpContext?.User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            Guid? userId = Guid.TryParse(userIdCliam, out var parse) ? parse : null;

            foreach(var item in _pendingEntry)
            {

                _logger.LogWarning("Save failed for {EntityName} ({Action}). User {UserId}, IP {IpAddress}. Error: {Error}",
                    item.EntityName, item.Action, userId, ipAddress, eventData.Exception.InnerException?.Message ?? eventData.Exception.Message);
            }

            _pendingEntry.Clear();

            return Task.CompletedTask;
        }
    }
}
