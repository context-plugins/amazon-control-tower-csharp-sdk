using System.Collections.Generic;

namespace AmazonControlTower.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The ARN of the resource.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// Tag keys to be removed from the resource.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
