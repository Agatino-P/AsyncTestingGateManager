
using GateManager.Api;

namespace GateManager.Tests;

using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

public sealed class ApiFixture : IDisposable
{
    public MultiGateManager GateManager { get; } = new MultiGateManager();

    public WebApplicationFactory<Program> WebApplicationFactory { get; }

    public ApiFixture()
    {
        WebApplicationFactory =
            new WebApplicationFactory<Program>()
                .WithWebHostBuilder(webHostBuilder =>
                {
                    webHostBuilder.ConfigureServices(services =>
                    {
                        ServiceDescriptor? existingDescriptor =
                            services.SingleOrDefault(descriptor => descriptor.ServiceType == typeof(IGateManager));

                        if (existingDescriptor is not null)
                        {
                            services.Remove(existingDescriptor);
                        }

                        services.AddSingleton<IGateManager>(GateManager);
                    });
                });
    }

    public void Dispose()
    {
        WebApplicationFactory.Dispose();
    }
}
