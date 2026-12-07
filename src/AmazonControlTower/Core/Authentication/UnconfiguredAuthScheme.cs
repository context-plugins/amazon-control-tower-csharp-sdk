using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonControlTower.Core.Exceptions;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Core.Authentication;

internal sealed class UnconfiguredAuthScheme(string name) : IAuthScheme
{
    public string Name { get; } = name;

    public ValueTask<AuthOutcome> Apply(HttpRequestMessage request, CancellationToken cancellationToken) =>
        throw AuthSchemeException.Unconfigured(CallContext.For(request), MissingSchemes.Of([[Name]]));
}
