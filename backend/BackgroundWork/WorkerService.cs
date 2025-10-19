using KYM.BackgroundWork;
using KYM.Schedules;

public class WorkerService : BackgroundService
{
    private readonly ILogger<WorkerService> _logger;
    private readonly IServiceProvider _serviceProvider;

    public WorkerService(
        ILogger<WorkerService> logger,
        IServiceProvider serviceProvider)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        
        _logger.LogInformation("Worker Service started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            var iterationStart = DateTime.UtcNow;

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var executor = scope.ServiceProvider.GetRequiredService<Executor>();
                var backgroundWorkers = GetBackgroundWorkers(scope);

                foreach (var worker in backgroundWorkers)
                {
                    await executor.RunWorkerWithRetryAsync(worker, stoppingToken,triggeredManually: false);
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Worker Service cancellation requested.");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during scheduled task execution.");
            }

            await DelayUntilNextIteration(iterationStart, stoppingToken);
        }

        _logger.LogInformation("Worker Service stopped.");
    }

    private List<IBackgroundWorker> GetBackgroundWorkers(IServiceScope scope)
    {
        // Currently only one, can expand in future
        var scheduledRunner = scope.ServiceProvider.GetRequiredService<IScheduleRunner>();
        return new List<IBackgroundWorker> { scheduledRunner };
    }

    

    


    

    private async Task DelayUntilNextIteration(DateTime iterationStart, CancellationToken stoppingToken)
    {
        var nextRun = iterationStart.AddMinutes(1);
        var intervalDelay = nextRun - DateTime.UtcNow;

        if (intervalDelay > TimeSpan.Zero)
        {
            try
            {
                await Task.Delay(intervalDelay, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // stop requested
            }
        }
    }
}
