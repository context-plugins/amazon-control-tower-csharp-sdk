using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.Controls;

/// <summary>
/// The inputs of the GetControlOperation operation.
/// </summary>
public sealed record GetControlOperationRequest
{
    public DisableControlOutput? Body { get; init; }
}
