using System.Net.Http;

namespace AmazonCodeguruProfiler.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
