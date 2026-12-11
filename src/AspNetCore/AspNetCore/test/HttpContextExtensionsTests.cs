namespace ClickView.GoodStuff.AspNetCore.Tests;

using Microsoft.AspNetCore.Http;
using Xunit;

public class HttpContextExtensionsTests
{
    [Fact]
    public void IsAjaxEndpoint_EndpointWithAjaxAttribute_ReturnsTrue()
    {
        var metadata = new EndpointMetadataCollection(new AjaxControllerAttribute());
        var endpoint = new Endpoint(requestDelegate: null, metadata, displayName: null);
        var context = CreateContext(endpoint);

        Assert.True(context.IsAjaxEndpoint());
    }

    [Fact]
    public void IsAjaxEndpoint_EndpointWithoutAjaxAttribute_ReturnsFalse()
    {
        var endpoint = new Endpoint(requestDelegate: null, EndpointMetadataCollection.Empty, displayName: null);
        var context = CreateContext(endpoint);

        Assert.False(context.IsAjaxEndpoint());
    }

    [Fact]
    public void IsAjaxEndpoint_NoEndpoint_ReturnsFalse()
    {
        var context = CreateContext(endpoint: null);

        Assert.False(context.IsAjaxEndpoint());
    }

    private static DefaultHttpContext CreateContext(Endpoint? endpoint)
    {
        var context = new DefaultHttpContext();
        context.SetEndpoint(endpoint);

        return context;
    }
}
