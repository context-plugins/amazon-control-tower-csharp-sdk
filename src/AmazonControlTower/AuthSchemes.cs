using AmazonControlTower.Core;
using AmazonControlTower.Core.Authentication;
using AmazonControlTower.Core.Authentication.ApiKey;

namespace AmazonControlTower;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonControlTowerClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_CONTROL_TOWER_SIGV4"));
    }
}
