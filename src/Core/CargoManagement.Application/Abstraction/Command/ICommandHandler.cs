namespace CargoManagement.Application.Abstraction.Command
{
    public interface ICommandHandler<TRequest, TResponse> : IRequestHandler<TRequest, Result<TResponse, IApplicationError>>
       where TRequest : ICommand<TResponse>
       where TResponse : notnull
    { }

    public interface ICommandHandler<TRequest> : IRequestHandler<TRequest, Result<Unit>>
        where TRequest : ICommand
    { }
}
