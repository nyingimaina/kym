using KYM.Persistance;
using Musketeer.Routing;

namespace KYM.Schedules
{
    public class SchedulesRouter : RouterBase
    {
        public override string RouteName => "schedules";

        public override HashSet<RouteDescription> RouteDescriptions => new()
        {
            new (
                endpoint: "upsert",
                httpMethod: HttpMethod.Post,
                handler: (Schedule schedule) =>
                {
                    return schedule.Upsert();
                }
            ),
            new (
                endpoint: "delete-by-id",
                httpMethod: HttpMethod.Get,
                handler: (Guid scheduleId) =>
                {
                    var schedule = new Schedule().GetById(scheduleId);
                    if(schedule is null)
                    {
                        return null;
                    }
                    return schedule.SoftDelete();
                }
            ),
            new (
                endpoint: "get-all",
                httpMethod: HttpMethod.Get,
                handler: () =>
                {
                    return new Schedule().GetAll();
                }
            ),
            new (
                endpoint: "get-by-id",
                httpMethod: HttpMethod.Get,
                handler: (Guid id) =>
                {
                    return new Schedule().GetById(id);
                }
            )
        };
    }
}