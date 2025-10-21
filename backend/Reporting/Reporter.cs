using auto_dial;
using KYM.Emailing;
using KYM.RunHistories;

namespace KYM.Reporting
{
    public interface IReporter
    {
        Task SendReportAsync(RunHistory runHistory);
    }

    [ServiceLifetime(ServiceLifetime.Scoped)]
    public class Reporter : IReporter
    {
        private readonly IEmailHelper emailHelper;
        private readonly IReportBuilder reportBuilder;
        private readonly ILogger<Reporter> logger;

        public Reporter(
            IEmailHelper emailHelper,
            IReportBuilder reportBuilder,
            ILogger<Reporter> logger
        )
        {
            this.emailHelper = emailHelper;
            this.reportBuilder = reportBuilder;
            this.logger = logger;
        }

        public async Task SendReportAsync(
            RunHistory runHistory
        )
        {
            try
            {
                var emailDetails = await reportBuilder.BuildReportAsync(runHistory);
                emailHelper.SendEmail(
                         emailDetails.Subject,
                         emailDetails.Body,
                         isHtml: true);
            }
            catch (System.Exception e)
            {
                logger.LogError(e, "Could not send report");
            }

        }
    }
}