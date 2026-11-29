using CommonGround.Management.Gateway.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace CommonGround.API.Tests.Gateway;

public sealed class OidcRemoteFailureTests
{
    [Fact]
    public async Task FailedCallback_RedirectsToThePostLoginPage()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Authentication:OIDC:PostLoginRedirect"] = "http://localhost:3000/home",
            })
            .Build();

        // A failed callback uses neither the token store, the environment nor the users API.
        var events = new OidcEventsFactory(null!, null!, null!, configuration, NullLogger<OidcEventsFactory>.Instance)
            .Create();

        var httpContext = new DefaultHttpContext();
        var context = new RemoteFailureContext(
            httpContext,
            new AuthenticationScheme(OpenIdConnectDefaults.AuthenticationScheme, null, typeof(OpenIdConnectHandler)),
            new OpenIdConnectOptions(),
            new AuthenticationFailureException("Correlation failed."));

        await events.RemoteFailure(context);

        Assert.True(context.Result?.Handled);
        Assert.Equal(StatusCodes.Status302Found, httpContext.Response.StatusCode);
        Assert.Equal("http://localhost:3000/home", httpContext.Response.Headers.Location);
    }
}
