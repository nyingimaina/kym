using auto_dial;
using KYM.Persistance;

namespace KYM.RunHistories
{
    [ExcludeFromDI]
    public class RunHistory : Model
    {
        public DateTimeOffset Start { get; set; }
        public DateTimeOffset End { get; set; }

        public string Result { get; set; } = string.Empty;

        public Guid ScheduleId { get; set; }

        public bool IsPlaceholder { get; set; }

        public bool WasManualRun { get; set; }

        public string ScheduleDisplayLabel { get; set; } = string.Empty;

    }
}