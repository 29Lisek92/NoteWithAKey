namespace NoteWithAKey.Api.Services;

public class NoteCleanUpService : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            Controllers.TextController.RemoveExpiredNotes(TimeSpan.FromHours(24));
        }
        
    }
}