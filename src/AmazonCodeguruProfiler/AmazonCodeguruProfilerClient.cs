using System.Net.Http;
using AmazonCodeguruProfiler.Api;
using AmazonCodeguruProfiler.Core;
using AmazonCodeguruProfiler.Core.Configuration;
using AmazonCodeguruProfiler.Core.Logging;
using AmazonCodeguruProfiler.Core.Models;

namespace AmazonCodeguruProfiler;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon CodeGuru Profiler. 4 operation(s).
/// </summary>
public sealed class AmazonCodeguruProfilerClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonCodeguruProfilerClient(HttpClient httpClient, AmazonCodeguruProfilerClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonCodeguruProfilerClient/2019-07-18 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2019-07-18"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_CODEGURU_PROFILER_LOG"),
            "AmazonCodeguruProfilerClient",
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

    public InternalApi InternalApi => field ??= new InternalApi(_rawClient, _server, _auth);

    public ProfilingGroups ProfilingGroups => field ??= new ProfilingGroups(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);
}
