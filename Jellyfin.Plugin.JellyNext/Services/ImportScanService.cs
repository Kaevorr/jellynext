using System;
using System.Linq;
using MediaBrowser.Model.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.JellyNext.Services;

/// <summary>Queues Jellyfin's built-in library scan after a confirmed import.</summary>
public sealed class ImportScanService
{
    private readonly ITaskManager _tasks;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ImportScanService> _logger;
    private readonly object _gate = new();
    private DateTimeOffset _lastQueued;

    /// <summary>Initializes a new instance of the <see cref="ImportScanService"/> class.</summary>
    /// <param name="tasks">Jellyfin's scheduled task manager.</param>
    /// <param name="cache">The processed import cache.</param>
    /// <param name="logger">The service logger.</param>
    public ImportScanService(ITaskManager tasks, IMemoryCache cache, ILogger<ImportScanService> logger)
    {
        _tasks = tasks;
        _cache = cache;
        _logger = logger;
    }

    internal bool Queue(string source, int providerId, int season, DateTimeOffset imported)
    {
        var key = ("JellyNext.ImportScan", source, providerId, season, imported);
        lock (_gate)
        {
            if (_cache.TryGetValue(key, out _))
            {
                return true;
            }

            var now = DateTimeOffset.UtcNow;
            if (now - _lastQueued < TimeSpan.FromSeconds(20))
            {
                return false;
            }

            var worker = _tasks.ScheduledTasks.FirstOrDefault(task => task.ScheduledTask.Key == "RefreshLibrary");
            if (worker is null)
            {
                return false;
            }

            _tasks.QueueScheduledTask(worker.ScheduledTask, new TaskOptions());
            _lastQueued = now;
            _cache.Set(key, true, TimeSpan.FromHours(3));
            _logger.LogInformation("Queued Jellyfin library scan after {Source} imported {ProviderId} season {Season}", source, providerId, season);
            return true;
        }
    }
}
