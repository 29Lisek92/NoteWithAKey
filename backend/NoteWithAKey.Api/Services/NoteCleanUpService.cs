using Microsoft.EntityFrameworkCore;
using NoteWithAKey.Api.Data;

namespace NoteWithAKey.Api.Services;

public class NoteCleanUpService(IServiceScopeFactory scopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            using var scope = scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var cutoff = DateTime.UtcNow - TimeSpan.FromHours(24);
            await db.Texts.Where(t => t.CreatedAt < cutoff).ExecuteDeleteAsync(stoppingToken);
        }
        
    }
}