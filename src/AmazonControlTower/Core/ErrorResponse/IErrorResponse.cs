using System.Threading;
using System.Threading.Tasks;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
