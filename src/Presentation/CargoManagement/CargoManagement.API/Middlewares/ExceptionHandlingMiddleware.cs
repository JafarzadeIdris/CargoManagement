using CargoManagement.Domain.Validation;
using FluentValidation;

namespace CargoManagement.API.Middlewares
{
    public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        private readonly RequestDelegate _next = next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger = logger;

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                _logger.LogWarning("Request was canceled by the client.");
                context.Response.StatusCode = StatusCodes.Status499ClientClosedRequest;
            }
            catch (ValidationException ex)
            {
                _logger.LogError(ex, "FluentValidation failed.");
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsJsonAsync(new { errors = ex.Errors.Select(e => e.ErrorMessage) });
            }
            catch (DomainValidationException ex)
            {
                _logger.LogError(ex, "Domain validation failed.");
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsJsonAsync(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message, ex.InnerException?.Message);
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(new { status = context.Response.StatusCode, message = ex.Message, errors = ex.InnerException?.Message });
            }
        }
    }
}
