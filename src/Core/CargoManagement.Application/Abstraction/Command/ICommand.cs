
namespace CargoManagement.Application.Abstraction.Command
{
    public interface ICommand<TResponse> : IRequest<Result<TResponse, IApplicationError>> where TResponse : notnull { }

    public interface ICommand : IRequest<Result<Unit>> { }
}
