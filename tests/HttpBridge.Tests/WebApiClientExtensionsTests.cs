using HttpBridge.Core;
using Microsoft.Extensions.DependencyInjection;
using WebApiClientCore.Attributes;
using HttpBridge.WebApiClient;

namespace HttpBridge.Tests;

public interface IProductsWebApiClient : IHealthCheckableWebApiClient
{
    [HttpGet("products/{id}")]
    Task<string> GetProductAsync(Guid id);
}

public class WebApiExtensionsTests
{
    [Fact]
    public async Task Registers_client_with_config_headers_policy_and_health()
    {
        StubHandler handler = new();
        ServiceCollection services = new();
        services.AddWebApiClient<IProductsWebApiClient, ProductsConfigurationOptions>(TestSupport.Config())
            .WithPolicy()
            .HttpClientBuilder.ConfigurePrimaryHttpMessageHandler(() => handler);

        using ServiceProvider sp = services.BuildServiceProvider();

        Assert.NotNull(sp.GetRequiredService<IProductsWebApiClient>());
        await TestSupport.VerifyHealthAsync(sp, handler);
    }

    [Fact]
    public async Task Authorization_handler_runs()
    {
        StubHandler handler = new();
        ServiceCollection services = new();
        services.AddWebApiClientWithAuthorization<IProductsWebApiClient, ProductsConfigurationOptions, AddAuthHeaderHandler>(
                TestSupport.Config())
            .HttpClientBuilder.ConfigurePrimaryHttpMessageHandler(() => handler);

        using ServiceProvider sp = services.BuildServiceProvider();

        await TestSupport.VerifyHealthAsync(sp, handler, expectAuth: true);
    }
}
