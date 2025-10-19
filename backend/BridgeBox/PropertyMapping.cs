using KYM.BridgeBox;

namespace BridgeBox
{
    public class PropertyMapping
    {
        public required string Source { get; set; }
        public required string Target { get; set; }

        public PropertyMappingFormatting? Formatting { get; set; }
    }
}