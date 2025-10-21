using auto_dial;
using BridgeBox;
using KYM.BackgroundWork;
using KYM.Configurations;
using KYM.Persistance;
using Microsoft.Extensions.Options;

namespace KYM.Schedules
{
    public interface IScheduleRunner : IBackgroundWorker
    {
        
    }

    [ServiceLifetime(ServiceLifetime.Scoped)]
    public class ScheduleRunner : IScheduleRunner
    {

        private readonly ILogger<ScheduleRunner> logger;
        private readonly BridgeBoxExporter bridgeBoxExporter;

        public ScheduleRunner(
            ILogger<ScheduleRunner> logger,
            IOptions<Configuration> config
        )
        {
            this.logger = logger;
            this.bridgeBoxExporter = new BridgeBoxExporter(
                (e) => logger.LogError(e.Message),
                (s) => logger.LogInformation(s),
                config.Value.BridgeBox);
        }

        public Task<IReadOnlyCollection<Schedule>> GetSchedulesAsync()
        {
            return Task.FromResult(new Schedule().GetAll());
        }

        public async Task<string> RunAsync(CancellationToken cancellationToken)
        {

            if (cancellationToken.IsCancellationRequested == false)
            {
                await bridgeBoxExporter.ExportAsync(cancellationToken);
            }
            return string.Empty;
        }
    }
}