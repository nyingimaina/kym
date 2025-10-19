using KYM.Persistance;
using KYM.Schedules;
using Musketeer.Routing;

namespace KYM.RunHistories
{
    public class RunHistoryRouter : RouterBase
    {
        public override string RouteName => "run-histories";

        public override HashSet<RouteDescription> RouteDescriptions => new HashSet<RouteDescription>
        {
            new RouteDescription(
                endpoint:"get-page",
                httpMethod:HttpMethod.Get,
                handler: (int page, int pageSize) =>
                {
                    var schedules = new Schedule().GetAll();
                    var histories = new RunHistory().GetPage(page, pageSize, fromEnd: true);
                    foreach (var specificHistory in histories)
                    {
                        var ownerShedule = schedules.FirstOrDefault(a => a.Id == specificHistory.ScheduleId);
                        specificHistory.ScheduleDisplayLabel = ownerShedule?.DisplayLabel ?? "Unknown";
                    }
                    return histories;
                }
            )
        };
    }
}