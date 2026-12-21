# GdNet.HealthChecks.RavenDB

Reusable ASP.NET Core health checks for GdNet applications.

Source: https://github.com/vndevpro/GdNet.HealthChecks

## RavenDB health check

`RavenDbHealthCheck` reuses an existing RavenDB `IDocumentStore` registered with dependency injection. It does not create or configure a separate document store, so the check inherits the store's URLs, database, conventions, and client certificate configuration.

### Usage

Register the shared RavenDB document store first, then add the health check:

```csharp
services.AddHealthChecks()
    .AddCheck<RavenDbHealthCheck>(
        name: "ravendb",
        failureStatus: HealthStatus.Unhealthy,
        timeout: TimeSpan.FromSeconds(5));
```

The health check returns `Healthy` with `RavenDB cluster is reachable` when the configured database responds. It returns `Unhealthy` with `RavenDB cluster is unavailable` for missing database configuration or RavenDB operation failures.

### Package upgrade

`RavenDB.Client` has been upgraded to **6.0.0**. The previous package version contained a vulnerability and should no longer be used.

This release ships **GdNet.HealthChecks.RavenDB version 6.0.0**.

