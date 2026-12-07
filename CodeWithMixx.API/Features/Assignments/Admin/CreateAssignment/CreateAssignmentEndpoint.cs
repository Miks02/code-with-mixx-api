using System.Net;
using CodeWithMixx.API.Common.Interfaces;
using CodeWithMixx.API.Common.Results;
using Microsoft.AspNetCore.Mvc;

namespace CodeWithMixx.API.Features.Assignments.Admin.CreateAssignment;

public class CreateAssignmentEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/assignments", async (
                [FromForm] CreateAssignmentRequest request,
                IHandler<CreateAssignmentRequest, Result<CreateAssignmentResponse>> handler) =>
            {
                var result = await handler.HandleAsync(request);
                return result.ToTypedResult(HttpStatusCode.Created);
            })
            .DisableAntiforgery()
            .WithTags("Assignments")
            .RequireAuthorization("AdminOnly")
            .Produces<CreateAssignmentResponse>()
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized);
        
        // I explicitly disabled AntiForgery because CSRF is practically impossible due to the setup of auth cookies.
        // Cookies are set with SameSite.Lax which practically means that CSRF is impossible in this app.
    }
}