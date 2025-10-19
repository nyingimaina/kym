using KYM.Persistance;

namespace KYM.BridgeBox
{
    public class BridgeBoxConfiguration
    {
        public string JobsFolder { get; set; } = string.Empty;

        public string MonitoredFolder { get; set; } = string.Empty;

        [PersistIgnore]
        public string MonitoredFolderAbsolute => Statics.TryGetInWorkingDirectory(MonitoredFolder);

        public bool DeleteAfterExport { get; set; }
    }
}