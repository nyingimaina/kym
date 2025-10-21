using System.Globalization;
using System.Text;
using auto_dial;
using KYM.RunHistories;

namespace KYM.Reporting
{
    public interface IReportBuilder
    {
        Task<(string Subject, string Body)> BuildReportAsync(RunHistory runHistory);
    }

    [ServiceLifetime(ServiceLifetime.Scoped)]
    public class ReportBuilder : IReportBuilder
    {
        private readonly string appName;

        public ReportBuilder()
        {
            this.appName = Statics.ApplicationName;
        }

        public Task<(string Subject, string Body)> BuildReportAsync(RunHistory runHistory)
        {
            var subject = BuildSubject(runHistory);
            var body = BuildBody(runHistory);
            return Task.FromResult((subject, body));
        }

        private string BuildSubject(RunHistory runHistory)
        {
            if (runHistory.Result == "Success")
            {
                return $"[{appName}] {runHistory.ScheduleDisplayLabel}: Completed successfully • {FormatDuration(runHistory.End - runHistory.Start)}";
            }
            else
            {
                return $"[{appName}] {runHistory.ScheduleDisplayLabel}: Failed • {runHistory.Result}";
            }
        }

        private string BuildBody(RunHistory runHistory)
        {
            var grid = new StringBuilder();
            grid.Append(RenderGridRow("Start", FormatDate(runHistory.Start)));
            grid.Append(RenderGridRow("End", FormatDate(runHistory.End)));
            grid.Append(RenderGridRow("Duration", FormatDuration(runHistory.End - runHistory.Start)));
            grid.Append(RenderGridRow("Manual Run?", runHistory.WasManualRun ? "Yes" : "No"));

            var status = runHistory.Result == "Success" ? "Success" : "Failed";
            var outcomeSummary = runHistory.Result == "Success"
                ? "Completed successfully."
                : runHistory.Result;

            var statusPill = runHistory.Result == "Success"
                ? "<span style=\"display:inline-block;background-color:#e6f4ea;color:#2d7a46; padding:6px 12px;border-radius:20px;font-weight:bold;font-size:14px;\">Success</span>"
                : $"<span style=\"display:inline-block;background-color:#fdeaea;color:#c62828; padding:6px 12px;border-radius:20px;font-weight:bold;font-size:14px;\">{runHistory.Result}</span>";

            var html = GetTemplate()
                .Replace("{AppName}", appName)
                .Replace("{ScheduleDisplayLabel}", runHistory.ScheduleDisplayLabel)
                .Replace("{StatusPill}", statusPill)
                .Replace("{GridRows}", grid.ToString())
                .Replace("{OutcomeSummary}", outcomeSummary)
                .Replace("{Start}", FormatDate(runHistory.Start))
                .Replace("{End}", FormatDate(runHistory.End))
                .Replace("{Duration}", FormatDuration(runHistory.End - runHistory.Start));

            return html;
        }

        private string RenderGridRow(string label, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            return $"<div class=\"grid-row\"><div class=\"grid-cell\"><strong>{label}</strong></div><div class=\"grid-cell\">{value}</div></div>";
        }

        private string FormatDate(DateTimeOffset dt) => dt.ToString("dd/MMM/yyyy hh:mm:ss tt", CultureInfo.InvariantCulture);

        private string FormatDuration(TimeSpan ts)
        {
            if (ts.TotalHours >= 1)
                return ts.ToString(@"h\:mm\:ss");
            return ts.ToString(@"m\:ss");
        }

        private string GetTemplate()
        {
            var executingDirectory = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location)!;
            var templatePath = Path.Combine(executingDirectory, "Reporting/Templates/BaseTemplate.html");
            return File.ReadAllText(templatePath);
        }
    }
}
