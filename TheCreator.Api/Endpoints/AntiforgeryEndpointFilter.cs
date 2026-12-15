using Microsoft.AspNetCore.Antiforgery;

namespace TheCreator.Api.Endpoints;

public class AntiforgeryEndpointFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        // halen de antiforgery-service op
        var antiforgery = context.HttpContext.RequestServices
            .GetRequiredService<IAntiforgery>();
        // controleren van het token
        var isValid = await antiforgery.IsRequestValidAsync(
            context.HttpContext);

        if (!isValid)
        {
            return Results.BadRequest(new
            {
                message = "Invalid or missing CSRF token."
            });
        }

        return await next(context);
    }
}