using Microsoft.Extensions.Diagnostics.HealthChecks;
using Raven.Client.Documents;
using Raven.Client.Documents.Operations;

namespace GdNet.HealthChecks.RavenDB;

/// <summary>
/// Checks RavenDB availability through an existing RavenDB document store.
/// </summary>
public class RavenDbHealthCheck(IDocumentStore documentStore) : IHealthCheck
{
    /// <inheritdoc />
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var database = documentStore.Database;
            if (string.IsNullOrWhiteSpace(database))
            {
                return HealthCheckResult.Unhealthy(
                    "RavenDB cluster is unavailable");
            }

            await documentStore.Maintenance
                .ForDatabase(database)
                .SendAsync(new GetStatisticsOperation(), cancellationToken)
                .ConfigureAwait(false);

            return HealthCheckResult.Healthy("RavenDB cluster is reachable");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy(
                "RavenDB cluster is unavailable",
                exception);
        }
    }
}
