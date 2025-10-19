namespace KYM.Configurations
{
    public class Configuration
    {
        public int MaxRetries { get; set; }
        public EmailConfiguration EmailConfiguration { get; set; } = new();
    }
}