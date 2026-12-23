using Soenneker.UnusualWhales.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.UnusualWhales.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface IUnusualWhalesOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached UnusualWhales client.</summary>
    ValueTask<UnusualWhalesOpenApiClient> Get(CancellationToken cancellationToken = default);
}
