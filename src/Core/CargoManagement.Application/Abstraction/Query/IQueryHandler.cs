namespace CargoManagement.Application.Abstraction.Query
{
    public interface IQueryHandler<TRequest, TResponse> : IRequestHandler<TRequest, Result<TResponse, IApplicationError>>
   where TRequest : IQuery<TResponse>
   where TResponse : notnull
    { }
    public interface IPaginateQueryHandler<TRequest, TResponse> : IRequestHandler<TRequest, Result<PaginateResponse<TResponse>, IApplicationError>>
        where TRequest : IPaginateQuery<TResponse>
        where TResponse : notnull
    { }
}
