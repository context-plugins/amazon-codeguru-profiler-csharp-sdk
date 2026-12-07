using System.Collections.Generic;

namespace AmazonCodeguruProfiler.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource that contains the tags to remove.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// A list of tag keys. Existing tags of resources with keys in this list are removed from the specified resource.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
