using auto_dial;

namespace KYM
{
    public static class ServiceRegistry
    {
        public static IServiceCollection RegisterCustomServices(this IServiceCollection services)
        {
            return services
                .AddAutoDial(options =>
                {
                    options.IfExceptionOccurs((exception) =>
                    {
                        // Handle the exception (log it, rethrow, etc.)
                        Console.WriteLine($"An error occurred during service registration: {exception.Message}");
                    });
                    options.InNamespaceStartingWith("KYM");
                    options.FromAssemblyOf<Program>();
                })
                .AddHostedService<WorkerService>();
                
        }
    }
}