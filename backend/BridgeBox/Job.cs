namespace BridgeBox
{
    public class Job
    {
        public required string Target { get; set; }
        public required object Bucket { get; set; }
        public required List<PropertyMapping> PropertyMappings { get; set; } = new List<PropertyMapping>();
    }
}