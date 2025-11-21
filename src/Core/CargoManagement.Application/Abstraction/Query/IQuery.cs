namespace CargoManagement.Application.Abstraction.Query
{
    public interface IPaginateQuery<TResponse> : IRequest<Result<PaginateResponse<TResponse>, IApplicationError>>
        where TResponse : notnull
    { }
    public interface IQuery<TResponse> : IRequest<Result<TResponse, IApplicationError>>
        where TResponse : notnull
    { }
}
