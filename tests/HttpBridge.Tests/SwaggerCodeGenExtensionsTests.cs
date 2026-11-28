using HttpBridge.Core;
using Microsoft.Extensions.DependencyInjection;
using HttpBridge.SwaggerCodeGen.Products;

namespace HttpBridge.Tests;

public class SwaggerCodeGenExtensionsTests
{
    [Fact]
    public async Task Generated_client_works_with_config_and_health()
    {
        StubHandler handler = new();
        ServiceCollection services = new();
        services.AddProductsClient(TestSupport.Config())
            .WithPolicy()
            .HttpClientBuilder.ConfigurePrimaryHttpMessageHandler(() => handler);

        using ServiceProvider sp = services.BuildServiceProvider();

        Guid id = Guid.NewGuid();
        Product product = await sp.GetRequiredService<IProductsClient>().GetProductByIdAsync(id);
        Assert.Equal("Keyboard", product.Name);
        Assert.Equal(ProductStatus.Published, product.Status);
        Assert.Equal($"/api/v1/products/{id}", handler.Requests.Single().RequestUri!.AbsolutePath);

        handler.Requests.Clear();
        await TestSupport.VerifyHealthAsync(sp, handler);
    }
}
