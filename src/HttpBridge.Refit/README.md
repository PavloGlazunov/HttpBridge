# HttpBridge.Refit

Helpers for building HTTP clients with [Refit](https://github.com/reactiveui/refit): registration from `appsettings.json`,
retry / circuit breaker via `Microsoft.Extensions.Http.Resilience`, optional authorization handler, health endpoints,
OData filter builder (in `HttpBridge.Core`).

Targets .NET 10, Refit 17.

## Usage

1. Define the client interface
   ```csharp
   public interface IProductsClient
   {
       [Get("/products/{id}")]
       Task<ApiResponse<Product>> GetProductAsync(Guid id);
   }
   ```
2. Create options. The section name is the class name without `ConfigurationOptions` (`Products`).
   ```csharp
   public class ProductsConfigurationOptions : BaseServiceConfigurationOptions;
   ```
   ```json
   { "Products": { "BaseUrl": "https://api.example.com/v1/", "Headers": { "api-key": "secret" }, "MaxRetry": 5 } }
   ```
3. Register
   ```csharp
   // headers argument is used only when the configuration has none
   services.AddRefitClient<IProductsClient, ProductsConfigurationOptions>(configuration,
           headers: new Dictionary<string, string> { ["X-Tenant"] = "acme" })
       .WithPolicy();   // retry + circuit breaker + timeouts from the options

   // authorization handler (DelegatingHandler) and named HttpClient
   services.AddRefitClientWithAuthorization<IProductsClient, ProductsConfigurationOptions, MyAuthHandler>(configuration, "productsApi")
       .WithPolicy();
   ```

`AddRefitClient` returns `ClientBuilder<TClient, TOptions>`; `.HttpClientBuilder` exposes the underlying `IHttpClientBuilder`.

> Refit 17 replaced `AddRefitClient` with the source-generated `AddRefitGeneratedClient`. This package wraps it, so the
> consuming code does not change. Refit 17 also needs `Refit.Reflection` for reflection-based System.Text.Json; the package
> references it and registers it for you.

## Health checks

Derive the client interface from `IHealthCheckableRefitClient` to get `/health` and `/health/deep`
(or `/{prefix}/health`, `/{prefix}/health/deep`). It is registered automatically as `IHealthCheckableApiClient`.

```csharp
public interface IRestApiClient : IHealthCheckableRefitClient
{
    Task<HealthCheckResult> GetCustomHealthAsync() => GetHealthAsync("prefix");
}

public class HealthController(IEnumerable<IHealthCheckableApiClient> clients)
{
    public async Task<HealthCheckResult[]> HealthAsync() =>
        await Task.WhenAll(clients.Select(x => x.GetHealthAsync()));
}
```

## OData filter

See `HttpBridge.Core`: `FilterQueryBuilder.CreateFilter<Product>(x => x.Name.Contains("test"))`.
