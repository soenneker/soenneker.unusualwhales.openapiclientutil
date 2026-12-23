using Soenneker.UnusualWhales.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.UnusualWhales.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class UnusualWhalesOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IUnusualWhalesOpenApiClientUtil _openapiclientutil;

    public UnusualWhalesOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IUnusualWhalesOpenApiClientUtil>(true);
    }

    [Test]
    public void Default()
    {

    }
}
