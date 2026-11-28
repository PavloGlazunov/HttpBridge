using HttpBridge.Core;
using HttpBridge.Core.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using HttpBridge.Refit;

namespace HttpBridge.Refitter.Products;

/// <summary>Adds <c>/health</c> endpoints to the generated client.</summary>
public partial interface IProductsApi : IHealthCheckableRefitClient;

/// <summary>Bound from section "Products".</summary>
public class ProductsConfigurationOptions : BaseServiceConfigurationOptions;

public static class ProductsServiceCollectionExtensions
{
    /// <summary>Registers the generated client from the "Products" configuration section.</summary>
    public static ClientBuilder<IProductsApi, ProductsConfigurationOptions> AddProductsClient(
        this IServiceCollection services,
        IConfiguration configuration) =>
        services.AddRefitClient<IProductsApi, ProductsConfigurationOptions>(configuration);
}
