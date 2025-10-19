using KYM.RunHistories;
using KYM.Schedules;
using KYM.Tasks;
using Musketeer.Routing;

namespace KYM
{
    public static class RouteRegistry
    {
        public static WebApplication RegisterCustomRoutes(this WebApplication webApplication)
        {

            var explicitRoutes = new List<RouterBase>
            {
                new TasksRouter(),
                new SchedulesRouter(),
                new RunHistoryRouter()
            };



            return webApplication.FinalizeRegistry(explicitRoutes.ToArray());
        }
        
        private static WebApplication FinalizeRegistry(
            this WebApplication webApplication,
            params RouterBase[] routers
        )
        {
            var routeGroupBuilder = webApplication.MapGroup("/").DisableAntiforgery();
            foreach (var specificRouter in routers)
            {
                specificRouter.RegisterEndpoints(routeGroupBuilder);
            }
            return webApplication;
        }
    }
}