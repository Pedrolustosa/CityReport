using CityReport.Application.Interfaces.Cqrs;

namespace CityReport.Application.Common.Cqrs;

internal abstract class RequestExecutorBase<TResult>
{
    public abstract Task<TResult> ExecuteAsync(IRequest<TResult> request, IServiceProvider services, CancellationToken cancellationToken);
}
