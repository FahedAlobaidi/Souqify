using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Souqify;
using Souqify.Application.Interfaces;
using Souqify.Infrastructure;
using SouqifyTests.Fakes;
using Testcontainers.PostgreSql;


namespace SouqifyTests
{
    public class SouqifyApiFactory : WebApplicationFactory<IApiMarker>,IAsyncLifetime
    {
        //A class from the Testcontainers.PostgreSql NuGet package.
        //Represents ONE PostgreSQL instance running in Docker.
        private readonly PostgreSqlContainer testcontainersDatabase = new PostgreSqlBuilder().WithDatabase("testdb").WithUsername("test").WithPassword("test").Build();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            //Turn Hangfire off, or the tests would use the dev database for Hangfire.
            //Program.cs reads this before builder.Build(), and an environment variable is already
            //loaded at that point. A setting added through this builder may arrive too late.
            Environment.SetEnvironmentVariable("Hangfire__Enabled", "false");

            builder.ConfigureLogging(logging =>
            {
                logging.ClearProviders();
            });

            builder.ConfigureServices(services =>
            {
                // Remove the existing DbContext registration
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<SouqifyDbContext>));

                if (descriptor != null)
                    services.Remove(descriptor);

                // Add DbContext with test container connection string
                services.AddDbContext<SouqifyDbContext>(options =>
                options.UseNpgsql(testcontainersDatabase.GetConnectionString()));

                // Replace the real email queue: it needs Hangfire, and Hangfire is off in the tests
                var emailQueueDescriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(IEmailQueue));

                if (emailQueueDescriptor != null)
                    services.Remove(emailQueueDescriptor);

                services.AddSingleton<IEmailQueue, FakeEmailQueue>();

                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<SouqifyDbContext>();
                db.Database.Migrate();
            });
        }


        public async Task InitializeAsync()
        {
            await testcontainersDatabase.StartAsync();
        }


        async Task IAsyncLifetime.DisposeAsync()
        {
            await testcontainersDatabase.StopAsync();
        }
    }
}
