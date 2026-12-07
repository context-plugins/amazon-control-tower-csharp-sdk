using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.Controls;

/// <summary>
/// The inputs of the UpdateEnabledControl operation.
/// </summary>
public sealed record UpdateEnabledControlOperationRequest
{
    public UpdateEnabledControlRequest? Body { get; init; }
}
