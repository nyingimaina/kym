using BridgeBox;
using KYM.BackgroundWork;
using KYM.Schedules;
using Microsoft.Extensions.Options;
using Musketeer.Routing;

namespace KYM.Tasks
{
    public class TasksRouter : RouterBase
    {
        public override string RouteName => "tasks";

        public override HashSet<RouteDescription> RouteDescriptions =>
        [
            new (
                endpoint: "scrape",
                httpMethod: HttpMethod.Get,
                handler: async (IScraperEngine engine, ILogger<TasksRouter> logger) =>
                {
                    try
                    {
                        logger.LogInformation("Scrape Request received.");
                        await engine.RunAsync().ConfigureAwait(false);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, ex.Message);
                        throw;
                    }
                }
            ),
            new (
                endpoint: "upload-to-m-files",
                httpMethod: HttpMethod.Get,
                handler: async (IOptions<ScraperConfig> options, ILogger<TasksRouter> logger) =>
                {
                    var bridgeBoxExporter = new BridgeBoxExporter(
                        onException: (Exception ex) => { logger.LogError(ex, ex.Message); },
                        logger: Console.WriteLine,
                        bridgeBoxConfigurations: options.Value.BridgeBox,
                        mFilesConfiguration: options.Value.MFilesConfiguration);

                    await bridgeBoxExporter.ExportAsync().ConfigureAwait(false);
                    return true;
                }
            ),
            new (
                endpoint: "run-now",
                httpMethod: HttpMethod.Get,
                handler: async (Executor executor, IScheduleRunner scheduleRunner) =>
                {
                   return await executor.RunWorkerWithRetryAsync(
                    worker: scheduleRunner,
                    stoppingToken: CancellationToken.None,
                    triggeredManually: true);
                })
        ];
    }
}