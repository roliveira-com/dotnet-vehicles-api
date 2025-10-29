using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotnetMinimalApi.Repository.DB;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using DotnetMinimalApi.Domain.Interface;
using DotnetMinimalTests.Mocks;

namespace DotnetMinimalTests.Helpers
{
    public class Setup
    {
        public const string PORT = "5001";
        public static TestContext testContext = default!;
        public static WebApplicationFactory<Startup> http = default!;
        public static HttpClient client = default!;

        // public static async Task ExecuteSqlCommandAsync(string sql)
        // {
        //     await new DBConfig().Database.ExecuteSqlRawAsync(sql);
        // }

        public static void ClassInit(TestContext testContext)
        {
            Setup.testContext = testContext;
            Setup.http = new WebApplicationFactory<Startup>();

            Setup.http = Setup.http.WithWebHostBuilder(builder =>
            {
                builder.UseSetting("https_port", Setup.PORT).UseEnvironment("Testing");

                builder.ConfigureTestServices(services =>
                {
                    services.Remove(services.Single(s => s.ServiceType == typeof(DbContextOptions<DBConfig>)));
                    services.AddDbContext<DBConfig>(options =>
                    {
                        options.UseInMemoryDatabase("TestDB");
                    });

                    services.AddScoped<IUserAdminService, UserAdminServiceMock>();
                });
            });

            Setup.client = Setup.http.CreateClient();
        }

        public static void ClassCleanup()
        {
            Setup.http.Dispose();
        }

    }
}