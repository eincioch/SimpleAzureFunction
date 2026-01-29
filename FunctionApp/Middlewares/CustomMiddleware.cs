using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Middleware;
using Microsoft.Extensions.Logging;

namespace FunctionApp.Middlewares;

public class CustomMiddleware(ILogger<CustomMiddleware> logger) : IFunctionsWorkerMiddleware
{
    public async Task Invoke(FunctionContext context, FunctionExecutionDelegate next)
    {
        logger.LogInformation("Middleware is supported with .NET Isolated Model!");

        await next.Invoke(context);

        logger.LogInformation("Middleware is supported with .NET Isolated Model!");
    }
}