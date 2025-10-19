using KYM.Schedules;

namespace KYM.BackgroundWork
{
    public interface IBackgroundWorker
    {
        Task<string> RunAsync(CancellationToken cancellationToken);

        Task<IReadOnlyCollection<Schedule>> GetSchedulesAsync();
        
    }
}