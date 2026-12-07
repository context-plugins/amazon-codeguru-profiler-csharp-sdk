using System.Net.Http.Headers;

namespace AmazonCodeguruProfiler.Core.Pagination.States;

internal interface IPageState<in TResponse, out TState>
{
    TState? Next(TResponse page, HttpResponseHeaders headers, int itemCount);
}
