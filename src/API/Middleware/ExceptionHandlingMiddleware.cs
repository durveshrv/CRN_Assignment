using Microsoft.AspNetCore.Mvc;
namespace API.Middleware;
public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
 public async Task InvokeAsync(HttpContext context){try{await next(context);}catch(Exception ex){logger.LogError(ex,"Unhandled request error");context.Response.StatusCode=500;context.Response.ContentType="application/problem+json";await context.Response.WriteAsJsonAsync(new ProblemDetails{Status=500,Title="An unexpected error occurred.",Instance=context.Request.Path});}}
}
