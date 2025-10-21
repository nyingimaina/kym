using auto_dial;
using KYM.Configurations;
using KYM.Persistance;
using KYM.Reporting;
using KYM.RunHistories;
using KYM.Schedules;
using Microsoft.Extensions.Options;

namespace KYM.BackgroundWork
{
    [ServiceLifetime(ServiceLifetime.Scoped)]
    public class Executor
    {
        private readonly int maxRetries = 10;

        private const int BaseDelaySeconds = 5;
        private readonly ILogger<Executor> logger;
        private readonly IReporter reporter;

        public Executor(
            ILogger<Executor> logger,
            IReporter reporter,
            IOptions<Configuration> options
        )
        {
            this.logger = logger;
            this.reporter = reporter;
            maxRetries = options.Value.MaxRetries;
        }

        public async Task<RunHistory?> RunWorkerWithRetryAsync(
            IBackgroundWorker worker,
            CancellationToken stoppingToken,
            bool triggeredManually)
        {
            RunHistory? runHistory = null;
            try
            {
                runHistory = await WorkerWithRetry(worker, stoppingToken, triggeredManually);
                return runHistory;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unexpected error during worker execution.");
                return runHistory;
            }
            finally
            {
                if (runHistory != null)
                {

                    runHistory.Upsert();
                    await reporter.SendReportAsync(runHistory);
                }
            }
        }

        private async Task<RunHistory?> WorkerWithRetry(
            IBackgroundWorker worker,
            CancellationToken stoppingToken,
            bool triggeredManually)
        {
            int attempt = 0;
            var runHistory = new RunHistory();

            while (attempt < maxRetries && !stoppingToken.IsCancellationRequested)
            {

                Schedule? dueSchedule = null;
                try
                {


                    dueSchedule = triggeredManually ? new Schedule
                    {
                        DisplayLabel = "Adhoc Run",
                    } : await GetDueSchedule(worker);

                    if (dueSchedule is null)
                    {
                        return null;
                    }
                    runHistory.Start = dueSchedule.ToScheduleLocalTime(DateTime.UtcNow);
                    var result = await worker.RunAsync(stoppingToken);
                    runHistory.ScheduleId = dueSchedule.Id;
                    runHistory.ScheduleDisplayLabel = dueSchedule.DisplayLabel;
                    runHistory.Result = string.IsNullOrEmpty(result) ? "Success" : result;
                    runHistory.Upsert();

                    logger.LogInformation(
                        $"Worker {worker.GetType().Name} completed successfully at {DateTime.UtcNow}.");
                    break; // success
                }
                catch (Exception ex)
                {
                    runHistory.Result = ex.ToString();
                    await HandleWorkerFailureAsync(worker, runHistory, ex, ++attempt, stoppingToken);
                }
                finally
                {
                    if (dueSchedule != null)
                    {
                        runHistory.End = dueSchedule.ToScheduleLocalTime(DateTime.UtcNow);
                    }
                }

            }

            return runHistory;
        }

        private async Task<Schedule?> GetDueSchedule(IBackgroundWorker backgroundWorker)
        {
            var unOrderedSchedules = await backgroundWorker.GetSchedulesAsync();
            var schedules = unOrderedSchedules

                .OrderBy(a => a.NextRun)
                .ToList();

            if (schedules == null || schedules.Count == 0)
                return null;

            var pageSize = schedules.Count * 5;
            var lastRunHistories = new RunHistory()
                .GetPage(page: 1, pageSize: pageSize, fromEnd: true)
                .Where(a => a.WasManualRun == false)
                .ToList();

            foreach (var specificSchedule in schedules)
            {
                // var nextRunLocalTime = specificSchedule.NextRun ?? DateTime.MaxValue;
                var scheduleRunHistory = lastRunHistories
                    .Where(a => a.ScheduleId == specificSchedule.Id)
                    .OrderByDescending(a => a.End)
                    .FirstOrDefault();
                if (scheduleRunHistory is null)
                {
                    var now = specificSchedule.ToScheduleLocalTime(DateTime.UtcNow)
                        .AddDays(-1);
                    new RunHistory
                    {
                        Start = now,
                        End = now,
                        Result = "Initial Run Placeholder",
                        ScheduleId = specificSchedule.Id,
                        IsPlaceholder = true
                    }.Upsert();
                    continue;
                }
                else
                {
                    var lastExpectedRunTime = specificSchedule.PreviousScheduledRun;
                    var lastSuccessfulRunTime = scheduleRunHistory.Start;
                    var currentUtcTime = DateTimeOffset.UtcNow;


                    bool scheduleHasUnmetExecution = lastExpectedRunTime > lastSuccessfulRunTime;


                    bool scheduledTimeHasPassed = lastExpectedRunTime < currentUtcTime;

                    bool isDue = scheduleHasUnmetExecution && scheduledTimeHasPassed;
                    if (isDue)
                    {
                        return specificSchedule;
                    }

                }
            }
            return null;
        }

        private async Task HandleWorkerFailureAsync(
            IBackgroundWorker worker,
            RunHistory runHistory,
            Exception ex,
            int attempt,
            CancellationToken stoppingToken)
        {
            runHistory.End = DateTime.UtcNow;
            runHistory.Result = ex.ToString();
            runHistory.Upsert();

            logger.LogWarning(ex, $"Worker {worker.GetType().Name} attempt {attempt} failed.");

            if (attempt >= maxRetries)
            {
                logger.LogError(ex, $"Worker {worker.GetType().Name} reached max retries. Moving to next worker.");
                return;
            }

            var delay = TimeSpan.FromSeconds(Math.Pow(2, attempt) * BaseDelaySeconds);
            logger.LogInformation($"Retrying worker {worker.GetType().Name} in {delay.TotalSeconds} seconds...");

            try
            {
                await Task.Delay(delay, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // graceful cancellation during retry delay
            }
        }
    }
}