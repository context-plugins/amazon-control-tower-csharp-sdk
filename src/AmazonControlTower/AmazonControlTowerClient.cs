using System.Net.Http;
using AmazonControlTower.Api;
using AmazonControlTower.Core;
using AmazonControlTower.Core.Configuration;
using AmazonControlTower.Core.Logging;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Control Tower. 9 operation(s).
/// </summary>
public sealed class AmazonControlTowerClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonControlTowerClient(HttpClient httpClient, AmazonControlTowerClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonControlTowerClient/2018-05-10 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2018-05-10"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_CONTROL_TOWER_LOG"),
            "AmazonControlTowerClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Baselines Baselines => field ??= new Baselines(_rawClient, _server, _auth);

    public Controls Controls => field ??= new Controls(_rawClient, _server, _auth);

    public LandingZones LandingZones => field ??= new LandingZones(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);
}
