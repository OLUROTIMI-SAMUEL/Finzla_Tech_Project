using Finzla_Tech_Project.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//namespace Finzla_Tech_Project.Endpoint

//{
//    public class WebhookApiFactory : WebApplicationFactory<Program>
//    {

//        protected override void ConfigureWebHost(IWebHostBuilder builder)
//        {
//            builder.ConfigureServices(services =>
//            {
//                // Remove the real PostgreSQL DbContext
//                var descriptor = services.SingleOrDefault(
//                    d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));

//                if (descriptor != null)
//                    services.Remove(descriptor);

//                // Replace with in-memory database for tests
//                services.AddDbContext<AppDbContext>(options =>
//                    options.UseInMemoryDatabase("TestDb"));
//            });
//        }

//    }
//}


namespace Finzla_Tech_Project.Tests
{
    public class WebhookApiFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove ALL DbContext registrations
                var descriptors = services
                    .Where(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>)
                             || d.ServiceType == typeof(AppDbContext))
                    .ToList();

                foreach (var d in descriptors)
                    services.Remove(d);

                // Fresh isolated InMemory DB per test run
                services.AddDbContext<AppDbContext>(options =>
                    options.UseInMemoryDatabase("TestDb_" + Guid.NewGuid()));
            });
        }
    }
}


