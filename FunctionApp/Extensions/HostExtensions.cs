using FunctionApp.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FunctionApp.Extensions;

public static class HostExtensions
{
    internal static void ApplyMigrations(this IHost host)
    {
        using var scope = host.Services.CreateScope();

        using var applicationDbContext =
            scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        applicationDbContext.Database.Migrate();
    }
}