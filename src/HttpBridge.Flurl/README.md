# HttpBridge.Flurl

Helpers for building HTTP clients with [Flurl.Http](https://flurl.dev): registration from `appsettings.json`,
System.Text.Json (camelCase), retry / circuit breaker via `Microsoft.Extensions.Http.Resilience`, optional authorization
handler and health endpoints. The `FlurlClient` wraps the `HttpClient` created by `IHttpClientFactory`, so all handlers
(resilience, authorization) apply. Targets .NET 10.

## Usage

```csharp
public class ProductsClient(HttpClient httpClient) : FlurlClientBase(httpClient)
{
    public Task<Product> GetProductAsync(Guid id) =>
        Client.Request("products", id).GetJsonAsync<Product>();
}

public class ProductsConfigurationOptions : BaseServiceConfigurationOptions;   // section "Products"
```
```json
{ "Products": { "BaseUrl": "https://api.example.com/v1/", "Headers": { "api-key": "secret" }, "MaxRetry": 5 } }
```
```csharp
services.AddFlurlClient<ProductsClient, ProductsConfigurationOptions>(configuration)
    .WithPolicy();

services.AddFlurlClientWithAuthorization<ProductsClient, ProductsConfigurationOptions, MyAuthHandler>(configuration, "productsApi")
    .WithPolicy();
```

`headers:` argument is used only when the configuration has no headers.

## Health checks

`FlurlClientBase` implements `IHealthCheckableApiClient` (`health`, `health/deep`, optional `{prefix}/...`) and is
registered as such automatically.

```csharp
HealthCheckResult r = await client.GetHealthAsync();
HealthCheckResult d = await client.GetDeepHealthAsync("prefix");
```
