using System.Net;
using Amazon.S3;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CodeWithMixx.API.Infrastructure.Exceptions.Handlers;

public class AmazonS3ExceptionHandler(
    ILogger<AmazonS3ExceptionHandler> logger,
    IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not AmazonS3Exception ex)
            return false;

        var traceId = httpContext.TraceIdentifier;
        var mapping = Map(ex);

        var logLevel = mapping.Status == StatusCodes.Status500InternalServerError ? LogLevel.Error : LogLevel.Warning;

        logger.Log(logLevel, ex,
            "Storage request failed. S3 status: {S3Status}, S3 error code: {S3ErrorCode}, S3 request ID: {S3RequestId}, TraceID: {TraceId}",
            (int)ex.StatusCode, ex.ErrorCode, ex.RequestId, traceId);

        httpContext.Response.StatusCode = mapping.Status;

        if (mapping.Status == StatusCodes.Status503ServiceUnavailable)
            httpContext.Response.Headers.RetryAfter = "5";

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Type = $"urn:codewithmixx-api:error:{mapping.Code}",
                Title = mapping.Title,
                Status = mapping.Status,
                Detail = mapping.Detail,
                Instance = httpContext.Request.Path,
                Extensions = { ["errorCode"] = mapping.Code }
            }
        });
    }

    private static StorageErrorMapping Map(AmazonS3Exception ex) => (ex.ErrorCode, ex.StatusCode) switch
    {
        ("EntityTooLarge", _) => new(
            StatusCodes.Status413PayloadTooLarge,
            "Storage.FileTooLarge",
            "File too large",
            "The uploaded file exceeds the maximum size allowed by the storage provider."),

        ("RequestTimeout", _) or (_, HttpStatusCode.GatewayTimeout) => new(
            StatusCodes.Status504GatewayTimeout,
            "Storage.Timeout",
            "Storage timeout",
            "The storage provider did not respond in time. Please try again."),

        ("SlowDown", _) or (_, HttpStatusCode.ServiceUnavailable) => new(
            StatusCodes.Status503ServiceUnavailable,
            "Storage.Unavailable",
            "Storage unavailable",
            "The storage provider is temporarily unavailable. Please try again shortly."),

        (_, >= HttpStatusCode.InternalServerError) => new(
            StatusCodes.Status502BadGateway,
            "Storage.ProviderError",
            "Storage provider error",
            "The storage provider failed to process the request. Please try again later."),

        _ => new(
            StatusCodes.Status500InternalServerError,
            "General.InternalServerError",
            "Internal server error",
            "An unexpected error occurred while processing the request. Please try again later or contact support if the problem persists.")
    };

    private sealed record StorageErrorMapping(int Status, string Code, string Title, string Detail);
}
