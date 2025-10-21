using KYM.BridgeBox;
using KYM.Emailing;

namespace KYM.Configurations
{
    public class Configuration
    {
        public int MaxRetries { get; set; }
        public EmailConfiguration Email { get; set; } = new();

        public BridgeBoxConfiguration BridgeBox { get; set; } = new();
    }
}