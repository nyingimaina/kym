using BridgeBox;
using KYM.BackgroundWork;
using KYM.Persistance;
using Microsoft.Extensions.Options;

namespace KYM.Schedules
{
    public interface IScheduleRunner : IBackgroundWorker
    {
        
    }

    public class ScheduleRunner : IScheduleRunner
    {
        private readonly IScraperEngine scraperEngine;
        private readonly ILogger<ScheduleRunner> logger;
        private readonly BridgeBoxExporter bridgeBoxExporter;

        public ScheduleRunner(
            IScraperEngine scraperEngine,
            ILogger<ScheduleRunner> logger,
            IOptions<ScraperConfig> config
        )
        {
            this.scraperEngine = scraperEngine;
            this.logger = logger;
            this.bridgeBoxExporter = new BridgeBoxExporter(
                (e) => logger.LogError(e.Message),
                (s) => logger.LogInformation(s),
                config.Value.BridgeBox,
                config.Value.MFilesConfiguration);
        }

        public Task<IReadOnlyCollection<Schedule>> GetSchedulesAsync()
        {
            return Task.FromResult(new Schedule().GetAll());
        }

        public async Task<string> RunAsync(CancellationToken cancellationToken)
        {
            
            await scraperEngine.RunAsync(cancellationToken);
            if (cancellationToken.IsCancellationRequested == false)
            {
                await bridgeBoxExporter.ExportAsync(cancellationToken);
            }
            return string.Empty;
        }
    }
}