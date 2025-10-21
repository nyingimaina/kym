using auto_dial;
using BridgeBox;
using KYM.BackgroundWork;
using KYM.Schedules;
using Microsoft.Extensions.Options;
using Musketeer.Routing;

namespace KYM.Tasks
{
    [ServiceLifetime(ServiceLifetime.Scoped)]
    public class TasksRouter : RouterBase
    {
        public override string RouteName => "tasks";

        public override HashSet<RouteDescription> RouteDescriptions =>
        [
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