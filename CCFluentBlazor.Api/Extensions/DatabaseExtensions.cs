using CCFluentBlazor.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CCFluentBlazor.Api.Extensions
{
    public static class DatabaseExtensions
    {
        public static void AddDatabase(this WebApplicationBuilder builder)
        {
            builder.Services.AddDbContext<CCFluentBlazorDbContext>(options =>
            {
                options.UseSqlServer(
                    builder.Configuration["KSM:CHANGE_ME_CONNECTION_STRING"]);
            });
        }

        public static async Task ApplyDatabaseMigrationsAsync(this WebApplication app)
        {
            await using (var scope = app.Services.CreateAsyncScope())
            {
                var db = scope.ServiceProvider
                    .GetRequiredService<CCFluentBlazorDbContext>();

                db.Database.SetCommandTimeout(TimeSpan.FromMinutes(10));

                using var timeout = new CancellationTokenSource(
                    TimeSpan.FromMinutes(15));

                using var linked = CancellationTokenSource.CreateLinkedTokenSource(
                    timeout.Token,
                    app.Lifetime.ApplicationStopping);

                await db.Database.MigrateAsync(linked.Token);
            }
        }
    }
}
