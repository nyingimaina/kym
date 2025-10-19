using auto_dial;
using KYM.Persistance;
using Cronos;

namespace KYM.Schedules
{

    [ExcludeFromDI]
    public class Schedule : Model
    {
        public string DisplayLabel { get; set; } = string.Empty;

        public string CronExpressionString { get; set; } = string.Empty;


        [PersistIgnore]
        public DateTimeOffset? NextRun
        {
            get
            {
                var parsedExpression = ParsedExpression;
                if (parsedExpression is null)
                {
                    return null;
                }

                DateTimeOffset? result = parsedExpression.GetNextOccurrence(DateTime.UtcNow, zone: TimezoneInformation);
                return result;
            }
        }



        [PersistIgnore]
        public DateTimeOffset? PreviousScheduledRun
        {
            get
            {
                TimeSpan searchWindow = TimeSpan.FromDays(7);
                var parsedExpression = ParsedExpression;
                if (parsedExpression is null)
                {
                    return null;
                }
                var pastOccurrences = parsedExpression.GetOccurrences(
                    from: DateTime.UtcNow.Subtract(searchWindow),
                    to: DateTime.UtcNow,
                    fromInclusive: false,
                    zone: TimezoneInformation,
                    toInclusive: false);

                var target = pastOccurrences.LastOrDefault();
                return target.DateTime;
            }
        }


        [PersistIgnore]
        private CronExpression? ParsedExpression
        {
            get
            {
                if (string.IsNullOrEmpty(CronExpressionString))
                {
                    return null;
                }
                
                return CronExpression.Parse(
                    expression: CronExpressionString, format: CronFormat.IncludeSeconds);
            }
        }

        public DateTimeOffset ToScheduleLocalTime(DateTime utcTime)
        {
            var localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, TimezoneInformation);
            var result = DateTime.SpecifyKind(localTime, DateTimeKind.Local);
            return result;
        }

        [PersistIgnore]
        private TimeZoneInfo TimezoneInformation => TimeZoneInfo.FindSystemTimeZoneById(TimezoneId ?? "UTC");


        public string TimezoneId { get; set; } = "UTC";

    }
}