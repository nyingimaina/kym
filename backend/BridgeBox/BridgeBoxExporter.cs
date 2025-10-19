using System.Text.Json;
using KYM;
using KYM.BridgeBox;
using KYM.BridgeBox.ValueFormatting;
using Newtonsoft.Json.Linq;

namespace BridgeBox
{

    public class BridgeBoxExporter
    {
        private static readonly SemaphoreSlim semaphore = new(1, 1);
        private readonly Action<Exception> onException;
        private readonly Action<string> logger;
        private readonly BridgeBoxConfiguration bridgeBoxConfiguration;

        private readonly Dictionary<string, IExportAdapter> exportAdapters;

        public BridgeBoxExporter(
            Action<Exception> onException,
            Action<string> logger,
            BridgeBoxConfiguration bridgeBoxConfigurations
        )
        {
            this.onException = onException;
            this.logger = logger;
            this.bridgeBoxConfiguration = bridgeBoxConfigurations;
            exportAdapters = new Dictionary<string, IExportAdapter>
            {
                
            };
        }

        public async Task ExportAsync(
            CancellationToken? cancellationToken = null
        )
        {
            try
            {
                await semaphore.WaitAsync().ConfigureAwait(false);
                var directory = bridgeBoxConfiguration.MonitoredFolderAbsolute;
                if (!Directory.Exists(directory))
                {
                    return;
                }
                var candidateDirectories = Directory.GetDirectories(directory);
                foreach (var specificDirectory in candidateDirectories)
                {
                    if (cancellationToken?.IsCancellationRequested ?? false) break;
                    await ParseDirectory(specificDirectory).ConfigureAwait(false);
                }
            }
            finally
            {
                _ = semaphore.Release();
            }
        }

        private async Task ParseDirectory(string directory)
        {
            try
            {
                if (IsBridgeBoxDirectory(directory))
                {
                    var files = Directory.GetFiles(directory);
                    var jsonFile = GetBridgeBoxJsonFile(files)!;
                    var formatter = new Formatter();

                    var fileToExport = Directory.GetFiles(directory).Single(a => a != jsonFile);
                    if (string.IsNullOrEmpty(fileToExport))
                    {
                        throw new Exception($"No file to export for {directory}");
                    }

                    var json = await File.ReadAllTextAsync(jsonFile)
                        .ConfigureAwait(false);

                    var jobName = JObject.Parse(json).Value<string>("Job");
                    if (string.IsNullOrEmpty(jobName))
                    {
                        throw new Exception($"Job name for {directory} is null or empty.");
                    }
                    
                    var jobFile = Path.Combine(bridgeBoxConfiguration.JobsFolder, $"{jobName}.json");
                    jobFile = Statics.TryGetInExecutablePath(jobFile);
                    if (!File.Exists(jobFile))
                    {
                        throw new Exception($"Job file {jobFile} does not exist.");
                    }
                    var job = JsonSerializer.Deserialize<Job>(await File.ReadAllTextAsync(jobFile).ConfigureAwait(false));
                    if (job == null)
                    {
                        throw new Exception($"Job file {jobFile} is null.");
                    }
                    if (exportAdapters.TryGetValue(job.Target, out var exportAdapter) == false)
                    {
                        throw new Exception($"Unknown export target {job.Target} for {directory}");
                    }
                    var values = new Dictionary<string, string>();
                    foreach (var specificPropertyMapping in job.PropertyMappings)
                    {
                        var sourceValue = JObject.Parse(json).Value<string>(specificPropertyMapping.Source);
                        values.Add(specificPropertyMapping.Target, formatter.GetFormattedValue(specificPropertyMapping, sourceValue) ?? string.Empty);
                    }

                    var exported = await exportAdapter.ExportAsync(fileToExport, job.Bucket, values).ConfigureAwait(false);
                    if (exported == false)
                    {
                        throw new Exception($"Failed to export {fileToExport} for {directory}. See logs for more information");
                    }
                    else
                    {
                        try
                        {
                            if (bridgeBoxConfiguration.DeleteAfterExport)
                            {
                                Directory.Delete(directory, true);
                            }
                            else
                            {
                                logger($"Deletion after export is disabled for {directory}");
                            }
                        }
                        catch (Exception ex)
                        {
                            var dummyFile = Path.Combine(directory, "deletion-failure.log");
                            await File.WriteAllTextAsync(dummyFile, ex.ToString()).ConfigureAwait(false);
                            onException(ex);
                        }
                    }
                }
                else
                {
                    var exceptionsDirectory = Path.Combine(bridgeBoxConfiguration.MonitoredFolderAbsolute, "Exceptions");
                    if (!Directory.Exists(exceptionsDirectory))
                    {
                        Directory.CreateDirectory(exceptionsDirectory);
                    }
                    var directoryName = directory.Split(Path.DirectorySeparatorChar).Last();
                    var destination = Path.Combine(exceptionsDirectory, directoryName);
                    Directory.Move(directory, destination);
                }
            }
            catch (Exception ex)
            {
                onException(ex);
            }
        }

        
        private bool IsBridgeBoxDirectory(string directory)
        {
            try
            {
                if (!Directory.Exists(directory))
                {
                    return false;
                }
                var files = Directory.GetFiles(directory);
                if (files.Length != 2)
                {
                    throw new Exception($@"{directory} does not appear to be a bridge box directory. Expected 2 files, found {files.Length}");
                }
                var jsonFile = GetBridgeBoxJsonFile(files);
                if (string.IsNullOrEmpty(jsonFile))
                {
                    throw new Exception($@"{directory} does not appear to be a bridge box directory. Missing bridgebox.json file.");
                }
                return true;
            }
            catch (Exception ex)
            {
                onException(ex);
                return false;
            }
        }

        private string? GetBridgeBoxJsonFile(string[] files)
        {
            var jsonFile = files.SingleOrDefault(a =>
                {
                    var isBridgeBoxJson = Path.GetFileName(a).Equals("bridgebox.json", StringComparison.OrdinalIgnoreCase);
                    return isBridgeBoxJson;
                });
            return jsonFile;
        }
    }





}