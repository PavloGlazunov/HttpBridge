# HttpBridge.SwaggerCodeGen

`HttpClient` client generated from an OpenAPI / Swagger document with [NSwag](https://github.com/RicoSuter/NSwag)
(.NET tool, no Java needed), wired up with configuration binding, resilience policies, authorization handler and health
endpoints. Targets .NET 10.

The package ships a working example generated from the sample Products API (`openapi/products.json`):

```csharp
services.AddProductsClient(configuration)   // section "Products"
    .WithPolicy();

Product product = await serviceProvider.GetRequiredService<IProductsClient>().GetProductByIdAsync(id);
```
```json
{ "Products": { "BaseUrl": "https://api.example.com/v1/", "MaxRetry": 3 } }
```

`ProductsClient` is a partial class: the generated half is `Generated/ProductsClient.g.cs`; `ProductsClient.cs` plugs in
System.Text.Json defaults (camelCase, enums as strings) and `IHealthCheckableApiClient`.

## Use it for your own API

1. Put the OpenAPI document in `openapi/` and copy `nswag.json`, changing `url`, `className`, `namespace`, `output`.
2. Generate (the generated file is committed, there is no build-time generation):
   ```powershell
   dotnet tool run nswag run nswag.json
   ```
3. Register any generated client with a constructor taking `HttpClient`:
   ```csharp
   services.AddSwaggerClient<IMyClient, MyClient, MyConfigurationOptions>(configuration).WithPolicy();
   services.AddSwaggerClientWithAuthorization<IMyClient, MyClient, MyConfigurationOptions, MyAuthHandler>(configuration);
   ```
   Add a partial class implementing `IHealthCheckableApiClient` (see `ProductsClient.cs`) to get health endpoints.
