using AmazonCodeguruProfiler.Models;

namespace AmazonCodeguruProfiler.Requests.Tags;

/// <summary>
/// The inputs of the TagResource operation.
/// </summary>
public sealed record TagResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource that the tags are added to.
    /// </summary>
    public required string ResourceArn { get; init; }

    public TagsRequest? Body { get; init; }
}
