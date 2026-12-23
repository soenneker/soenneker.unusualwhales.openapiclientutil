using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.UnusualWhales.HttpClients.Registrars;
using Soenneker.UnusualWhales.OpenApiClientUtil.Abstract;

namespace Soenneker.UnusualWhales.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class UnusualWhalesOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="UnusualWhalesOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddUnusualWhalesOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddUnusualWhalesOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IUnusualWhalesOpenApiClientUtil, UnusualWhalesOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="UnusualWhalesOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddUnusualWhalesOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddUnusualWhalesOpenApiHttpClientAsSingleton()
                .TryAddScoped<IUnusualWhalesOpenApiClientUtil, UnusualWhalesOpenApiClientUtil>();

        return services;
    }
}
