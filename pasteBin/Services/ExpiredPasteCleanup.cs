using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using pasteBin.Models;

namespace pasteBin.Services
{
    public class ExpiredPasteCleanupOptions
    {
        /// <summary>Time of day (server time) at which expired pastes are deleted, once a day. Default: midnight.</summary>
        public TimeSpan RunAt { get; set; } = TimeSpan.Zero;
    }

    /// <summary>
    /// Once a day, deletes pastes whose ExpiresAt has passed. Expired pastes are already hidden
    /// (shown as "does not exist or has expired") from the moment they expire; this only frees the space.
    /// </summary>
    public class ExpiredPasteCleanup : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ExpiredPasteCleanup> _logger;
        private readonly TimeSpan _runAt;

        public ExpiredPasteCleanup(IServiceScopeFactory scopeFactory, IOptions<ExpiredPasteCleanupOptions> options, ILogger<ExpiredPasteCleanup> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _runAt = options.Value.RunAt; // validated at startup (Program.cs)
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Clean up once at startup, then daily at RunAt. Under IIS the worker process is started on the
            // first request and stopped after the idle timeout or a recycle, so it is often not alive at RunAt:
            // without the startup run, a site that is idle at that hour would never delete anything.
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await DeleteExpiredAsync(stoppingToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // e.g. database unreachable: try again at the next run instead of stopping the app.
                    _logger.LogError(ex, "Deleting expired pastes failed.");
                }

                var next = NextRun(DateTime.Now);
                _logger.LogInformation("Next expired-paste cleanup at {NextRun}.", next);

                // Re-check after waking: Task.Delay can return slightly early.
                while (DateTime.Now < next)
                    await Task.Delay(next - DateTime.Now, stoppingToken);
            }
        }

        private DateTime NextRun(DateTime now)
        {
            var today = now.Date + _runAt;
            return today > now ? today : today.AddDays(1);
        }

        private async Task DeleteExpiredAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<PasteBinContext>();

            var now = DateTime.Now; // same clock as Item.Date
            var deleted = await db.Items
                .Where(x => x.ExpiresAt != null && x.ExpiresAt <= now)
                .ExecuteDeleteAsync(cancellationToken);

            _logger.LogInformation("Deleted {Count} expired paste(s).", deleted);
        }
    }
}
