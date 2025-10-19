namespace BridgeBox
{
    public interface IExportAdapter
    {
        Task<bool> ExportAsync(string file, object bucket, Dictionary<string, string> values);
    }
}