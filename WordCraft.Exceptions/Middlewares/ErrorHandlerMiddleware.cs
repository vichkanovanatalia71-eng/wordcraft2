using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using WordCraft.Exceptions.Exceptions;
using WordCraft.Models;

namespace WordCraft.Exceptions.Middlewares;

public class ErrorHandlerMiddleware
{
    private readonly RequestDelegate _next;
    
    public ErrorHandlerMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            if (ex is ExceptionBase exceptionBase)
            {
                await HandleException(context, exceptionBase);
            }
            else
            {
                await HandleException(context, new ExceptionBase(ex.Message));
            }
        }
    }

    private static async Task HandleException(HttpContext context, ExceptionBase error)
    {
        HttpStatusCode status;
        var message = error.Message;

        switch (error)
        {
            case BadRequestException:
                status = HttpStatusCode.BadRequest;
                break;
            case NotFoundException:
                status = HttpStatusCode.NotFound;
                break;
            case UnsupportedMediaTypeException:
                status = HttpStatusCode.UnsupportedMediaType;
                break;
            case RequestEntityTooLargeException:
                status = HttpStatusCode.RequestEntityTooLarge;
                break;
            default:
                status = HttpStatusCode.InternalServerError;
                break;
        }

        var response = context.Response;
        
        response.ContentType = "application/json";
        response.StatusCode = (int)status;
        
        var result = JsonSerializer.Serialize(new ErrorHandlerResponse
        {
            Message = message,
            Key = error.Key
        });

        await response.WriteAsync(result);
    }
}