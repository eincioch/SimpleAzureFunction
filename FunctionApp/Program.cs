using FunctionApp.Database;
using FunctionApp.Extensions;
using FunctionApp.Middlewares;
using FunctionApp.Services;
using FunctionApp.Services.Abstraction;
using Microsoft.Azure.Functions.Worker.Extensions.OpenApi.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication(builder =>
    {
        builder.UseMiddleware<CustomMiddleware>();
    })
    .ConfigureServices((context, services) =>
    {
        var configuration = context.Configuration;

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration["Postgres"]));

        services.AddScoped<IProductService, ProductService>();
    })
    .ConfigureOpenApi()
    .Build();

host.ApplyMigrations();

host.Run();