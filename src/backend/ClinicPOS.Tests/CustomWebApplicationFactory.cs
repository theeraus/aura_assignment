using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ClinicPOS.Infrastructure.Persistence;
using ClinicPOS.Domain.Entities;
using ClinicPOS.Domain.Enums;
using ClinicPOS.Application.Interfaces;
using System;
using System.Linq;

namespace ClinicPOS.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove DbContext
            var dbContextDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ClinicPosDbContext>));
            if (dbContextDescriptor != null) services.Remove(dbContextDescriptor);

            services.AddDbContext<ClinicPosDbContext>(options =>
            {
                options.UseInMemoryDatabase("InMemoryDbForTesting");
            });

            // Remove Redis Cache
            var cacheDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(ICacheService));
            if (cacheDescriptor != null) services.Remove(cacheDescriptor);

            services.AddMemoryCache();
            services.AddScoped<ICacheService, InMemoryCacheService>();

            // Remove RabbitMQ Publisher
            var eventDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IEventPublisher));
            if (eventDescriptor != null) services.Remove(eventDescriptor);

            services.AddSingleton<IEventPublisher, NoOpEventPublisher>();

            // Build SP and Seed...
            var sp = services.BuildServiceProvider();
            using (var scope = sp.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ClinicPosDbContext>();
                db.Database.EnsureCreated();
                try
                {
                    SeedUtilities.InitializeDbForTests(db);
                }
                catch (Exception ex)
                {
                    // logger.LogError(ex, "An error occurred seeding the database with test messages. Error: {Message}", ex.Message);
                }
            }
        });
    }
}
