using AmazonCodeguruProfiler.Core;
using AmazonCodeguruProfiler.Core.Authentication;
using AmazonCodeguruProfiler.Core.Authentication.ApiKey;

namespace AmazonCodeguruProfiler;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonCodeguruProfilerClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_CODEGURU_PROFILER_SIGV4"));
    }
}
