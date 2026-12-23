using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.UnusualWhales.HttpClients.Abstract;
using Soenneker.UnusualWhales.OpenApiClientUtil.Abstract;
using Soenneker.UnusualWhales.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.UnusualWhales.OpenApiClientUtil;

public sealed class UnusualWhalesOpenApiClientUtil : IUnusualWhalesOpenApiClientUtil
{
    private readonly AsyncSingleton<UnusualWhalesOpenApiClient> _client;

    public UnusualWhalesOpenApiClientUtil(IUnusualWhalesOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<UnusualWhalesOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new UnusualWhalesOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<UnusualWhalesOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
