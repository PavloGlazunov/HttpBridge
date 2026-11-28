using HttpBridge.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Refit;
using HttpBridge.Refit;

namespace HttpBridge.Tests;

public interface IProductsRefitClient : IHealthCheckableRefitClient
{
    [Get("/products/{id}")]
    Task<string> GetProductAsync(Guid id);
}

public class RefitExtensionsTests
{
    [Fact]
    public async Task Registers_client_with_config_headers_policy_and_health()
    {
        StubHandler handler = new();
        ServiceCollection services = new();
        services.AddRefitClient<IProductsRefitClient, ProductsConfigurationOptions>(TestSupport.Config())
            .WithPolicy()
            .HttpClientBuilder.ConfigurePrimaryHttpMessageHandler(() => handler);

        using ServiceProvider sp = services.BuildServiceProvider();

        Assert.NotNull(sp.GetRequiredService<IProductsRefitClient>());
        await TestSupport.VerifyHealthAsync(sp, handler);
    }

    [Fact]
    public async Task Authorization_handler_runs()
    {
        StubHandler handler = new();
        ServiceCollection services = new();
        services.AddRefitClientWithAuthorization<IProductsRefitClient, ProductsConfigurationOptions, AddAuthHeaderHandler>(
                TestSupport.Config())
            .HttpClientBuilder.ConfigurePrimaryHttpMessageHandler(() => handler);

        using ServiceProvider sp = services.BuildServiceProvider();

        await TestSupport.VerifyHealthAsync(sp, handler, expectAuth: true);
    }

    [Fact]
    public void Headers_argument_is_used_when_config_has_none()
    {
        ServiceCollection services = new();
        var cfg = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string> { ["Products:BaseUrl"] = "https://products.test/" })
            .Build();

        var builder = services.AddRefitClient<IProductsRefitClient, ProductsConfigurationOptions>(
            cfg, headers: new Dictionary<string, string> { ["api-key"] = "from-code" });

        Assert.Equal("from-code", builder.Options.Headers["api-key"]);
    }
}
