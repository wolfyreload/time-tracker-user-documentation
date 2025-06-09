using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using TaskTracker.Business;

namespace TaskTracker.API.Test;

public class IntegrationTestWebApplicationFactory : WebApplicationFactory<Startup>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Hardcode the environment to Development
        builder.UseEnvironment("Development");

    }
}