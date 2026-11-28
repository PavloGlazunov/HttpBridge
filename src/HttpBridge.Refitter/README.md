# HttpBridge.Refitter

Refit client generated from an OpenAPI document with [Refitter](https://github.com/christianhelle/refitter), wired up with
`HttpBridge.Refit`: configuration binding, resilience policies, authorization handler, health endpoints. Targets .NET 10.

The package ships a working example generated from the sample Products API (`openapi/products.json`):

```csharp
services.AddProductsClient(configuration)   // section "Products"
    .WithPolicy();

Product product = await serviceProvider.GetRequiredService<IProductsApi>().GetProductById(id);
```
```json
{ "Products": { "BaseUrl": "https://api.example.com/v1/", "MaxRetry": 3 } }
```

`IProductsApi` is a partial interface: the generated half is `Generated/ProductsApi.g.cs`, the other half (`ProductsApi.cs`)
adds `IHealthCheckableRefitClient` and the options class.

## Use it for your own API

1. Put the OpenAPI document in `openapi/` and copy `.refitter`, changing `openApiPath`, `namespace`, `interfaceName`.
2. Install the tool once: `dotnet tool install Refitter` (this repo pins it in `.config/dotnet-tools.json`).
3. Generate (the generated file is committed, there is no build-time generation):
   ```powershell
   dotnet tool run refitter --settings-file .refitter
   ```
4. Add a partial declaration so the client gets health endpoints and register it with `AddRefitClient<IYourApi, YourConfigurationOptions>(configuration)`.
