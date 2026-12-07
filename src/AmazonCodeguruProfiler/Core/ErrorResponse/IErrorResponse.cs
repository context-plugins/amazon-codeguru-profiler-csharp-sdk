using System.Threading;
using System.Threading.Tasks;
using AmazonCodeguruProfiler.Core.Models;

namespace AmazonCodeguruProfiler.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
