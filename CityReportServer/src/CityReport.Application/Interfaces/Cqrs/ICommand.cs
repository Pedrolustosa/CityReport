namespace CityReport.Application.Interfaces.Cqrs;

public interface ICommand<TResult> : IRequest<TResult>;
