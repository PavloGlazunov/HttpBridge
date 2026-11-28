using System.Text.Json;
using HttpBridge.Core;
using HttpBridge.Core.Infrastructure;
using HttpBridge.Core.Models;
using HttpBridge.Core.Utils;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HttpBridge.SwaggerCodeGen.Products;

/// <summary>Adds System.Text.Json defaults and <c>health</c> endpoints to the generated client.</summary>
public partial class ProductsClient : IHealthCheckableApiClient
{
    static partial void UpdateJsonSerializerSettings(JsonSerializerOptions settings) =>
        JsonSerializationSettingsBuilder.SetDefaultJsonOptions(settings);

    public Task<HealthCheckResult> GetHealthAsync(string prefix = null) => ReadHealthAsync(prefix, "health");

    public Task<HealthCheckResult> GetDeepHealthAsync(string prefix = null) => ReadHealthAsync(prefix, "health/deep");

    private Task<HealthCheckResult> ReadHealthAsync(string prefix, string path) =>
        ResponseHelper.ReadHealthAsync(_httpClient.GetAsync(string.IsNullOrEmpty(prefix) ? path : $"{prefix}/{path}"));
}

/// <summary>Bound from section "Products".</summary>
public class ProductsConfigurationOptions : BaseServiceConfigurationOptions;

public static class ProductsServiceCollectionExtensions
{
    /// <summary>Registers the generated client from the "Products" configuration section.</summary>
    public static ClientBuilder<IProductsClient, ProductsConfigurationOptions> AddProductsClient(
        this IServiceCollection services,
        IConfiguration configuration) =>
        services.AddSwaggerClient<IProductsClient, ProductsClient, ProductsConfigurationOptions>(configuration);
}
