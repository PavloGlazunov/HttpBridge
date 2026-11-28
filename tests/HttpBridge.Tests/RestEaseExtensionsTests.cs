using HttpBridge.Core;
using Microsoft.Extensions.DependencyInjection;
using RestEase;
using HttpBridge.RestEase;

namespace HttpBridge.Tests;

public interface IProductsRestEaseClient : IHealthCheckableRestEaseClient
{
    [Get("products/{id}")]
    Task<string> GetProductAsync([Path] Guid id);
}

public class RestEaseExtensionsTests
{
    [Fact]
    public async Task Registers_client_with_config_headers_policy_and_health()
    {
        StubHandler handler = new();
        ServiceCollection services = new();
        services.AddRestEaseClient<IProductsRestEaseClient, ProductsConfigurationOptions>(TestSupport.Config())
            .WithPolicy()
            .HttpClientBuilder.ConfigurePrimaryHttpMessageHandler(() => handler);

        using ServiceProvider sp = services.BuildServiceProvider();

        Assert.NotNull(sp.GetRequiredService<IProductsRestEaseClient>());
        await TestSupport.VerifyHealthAsync(sp, handler);
    }

    [Fact]
    public async Task Authorization_handler_runs()
    {
        StubHandler handler = new();
        ServiceCollection services = new();
        services.AddRestEaseClientWithAuthorization<IProductsRestEaseClient, ProductsConfigurationOptions, AddAuthHeaderHandler>(
                TestSupport.Config())
            .HttpClientBuilder.ConfigurePrimaryHttpMessageHandler(() => handler);

        using ServiceProvider sp = services.BuildServiceProvider();

        await TestSupport.VerifyHealthAsync(sp, handler, expectAuth: true);
    }
}
