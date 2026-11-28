# HttpBridge.Core

Shared building blocks used by the `HttpBridge.*` packages (Refit, RestEase, RestSharp, Flurl.Http, WebApiClient, ...).
Reference it directly only if you write your own library adapter.

- `BaseServiceConfigurationOptions` - base URL, headers, retry, timeout, circuit breaker settings (bound from appsettings.json).
- `ResiliencePolicies.WithPolicy` - `AddStandardResilienceHandler` configured from the options.
- `IHealthCheckableApiClient` - library-agnostic `/health` and `/health/deep` contract. Probes never throw and never return
  null: transport errors and non-success statuses become an `Unhealthy` result, a JSON body with `status` is used as is.
- `HttpClientRegistration` - option binding, HttpClient defaults, auth handler, health registration. `BaseUrl` must be an
  absolute URL (checked at registration); a trailing `/` is added so base paths such as `https://host/api/v1` are kept.
- `FilterQueryBuilder` - builds OData `$filter` from a LINQ expression.

## OData filter

```csharp
FilterQueryBuilder.CreateFilter<Product>(x => x.Id == Guid.Empty);
// id eq '00000000-0000-0000-0000-000000000000'
FilterQueryBuilder.CreateFilter<Product>(x => x.Created > date);       // date is a captured DateTime
// created gt 1999-12-31T23:59:59.0000000Z
FilterQueryBuilder.CreateFilter<Product>(x => x.Name.Contains("test"));
// contains(name,'test')
FilterQueryBuilder.CreateFilter<Product>(x => x.Name.StartsWith("test"));
// startswith(name,'test')
FilterQueryBuilder.CreateFilter<Product>(x => names.Contains(x.Name)); // names is string[], List<string>, HashSet<string>
// name in ('first','last')
FilterQueryBuilder.CreateFilter<Product>(x => x.Category.Name == "a");
// category/name eq 'a'
FilterQueryBuilder.CreateFilter<Product>(x => x.InStock && (x.Stock > 5 || x.Stock < 1));
// inStock and (stock gt 5 or stock lt 1)
FilterQueryBuilder.CreateFilter<Product>(x => !x.InStock);                     // not inStock
FilterQueryBuilder.CreateFilter<Product>(x => x.Name == "Men's Shirt");            // name eq 'Men''s Shirt'
FilterQueryBuilder.CreateFilter<Product>(x => x.Status == Status.Published);       // status eq 'Published'
```

Property names are camelCased, nested members use `/`. Single quotes in strings are doubled, numbers and dates are
formatted with the invariant culture (dates as UTC, `Unspecified` is treated as UTC).
`new DateTime(...)` inside the lambda is not supported - capture the value in a variable first.
