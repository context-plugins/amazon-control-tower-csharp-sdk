using System.Net.Http;

namespace AmazonControlTower.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
