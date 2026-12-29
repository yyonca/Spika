using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using ValidationException = FluentValidation.ValidationException;

namespace Spika.Api.Common;

public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is ValidationException validationException)
        {
            var validationProblemDetails = new ValidationProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Girilen bilgilerde hata var."
            };

            foreach (var error in validationException.Errors)
            {
                validationProblemDetails.Errors[error.PropertyName] =
                    validationProblemDetails.Errors.TryGetValue(error.PropertyName, out var existing)
                        ? [.. existing, error.ErrorMessage]
                        : [error.ErrorMessage];
            }

            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            await httpContext.Response.WriteAsJsonAsync(validationProblemDetails, cancellationToken);
            return true;
        }

        var (statusCode, title) = exception switch
        {
            AuthenticationException => (StatusCodes.Status401Unauthorized, exception.Message),
            ForbiddenException => (StatusCodes.Status403Forbidden, exception.Message),
            NotFoundException => (StatusCodes.Status404NotFound, exception.Message),
            ConflictException => (StatusCodes.Status409Conflict, exception.Message),
            UnprocessableException => (StatusCodes.Status422UnprocessableEntity, exception.Message),
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "Kayıt başka biri tarafından değiştirildi. Sayfayı yenileyip tekrar deneyin."),
            _ => (StatusCodes.Status500InternalServerError, "Beklenmeyen bir hata oluştu.")
        };

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = statusCode,
            Title = title
        }, cancellationToken);

        return true;
    }
}
