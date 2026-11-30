using System.Collections.Concurrent;
using CityReport.Application.Interfaces.Cqrs;

namespace CityReport.Application.Common.Cqrs;

public sealed class Dispatcher(IServiceProvider services) : IDispatcher
{
    private static readonly ConcurrentDictionary<(Type Request, Type Result), object> Executors = new();

    public Task<TResult> SendAsync<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default) =>
        ExecuteAsync(command, cancellationToken);

    public Task<TResult> QueryAsync<TResult>(IQuery<TResult> query, CancellationToken cancellationToken = default) =>
        ExecuteAsync(query, cancellationToken);

    private Task<TResult> ExecuteAsync<TResult>(IRequest<TResult> request, CancellationToken cancellationToken)
    {
        var key = (request.GetType(), typeof(TResult));
        var executor = (RequestExecutorBase<TResult>)Executors.GetOrAdd(key, static pair =>
            Activator.CreateInstance(typeof(RequestExecutor<,>).MakeGenericType(pair.Request, pair.Result))!);
        return executor.ExecuteAsync(request, services, cancellationToken);
    }
}
