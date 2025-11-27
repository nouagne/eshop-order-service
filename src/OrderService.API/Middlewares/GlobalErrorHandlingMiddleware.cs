using Microsoft.AspNetCore.Mvc;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IWebHostEnvironment;

namespace OrderService.API.MiddleWares;

public sealed class GlobalErrorHandlingMiddleware(RequestDelegate next, ILogger<GlobalErrorHandlingMiddleware> logger,
    IHostingEnvironment environment)
{
    public async Task Invoke(HttpContext ctx)
    {
        try
        {
            await next(ctx);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception for {Path}", ctx.Request.Path);
            
            ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
            ctx.Response.ContentType = "application/problem+json";

            var details = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Internal Server Error",
                Instance = ctx.Request.Path,
                Detail = environment.IsDevelopment() ? ex.Message : "An unexpected error occurred"
            };
            
            details.Extensions.Add("traceId", ctx.TraceIdentifier);
            
            await ctx.Response.WriteAsJsonAsync(details);
        }
    }
}