using Microsoft.AspNetCore.Diagnostics;
using NTierArchitecture.WebAPI.Filters;
using TS.Result;

namespace NTierArchitecture.WebAPI;

public sealed class ExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is ValidationExceptionEx validationException)
        {
            var errors = validationException.Errors.SelectMany(s => s.Value).ToList();
            var validRes = Result<string>.Failure(422, errors);
            httpContext.Response.StatusCode = 422;
            await httpContext.Response.WriteAsJsonAsync(validRes);
            return true;
        }

        var res = Result<string>.Failure(exception.Message);
        httpContext.Response.StatusCode = 500;

        await httpContext.Response.WriteAsJsonAsync(res);

        return true;
    }
}
