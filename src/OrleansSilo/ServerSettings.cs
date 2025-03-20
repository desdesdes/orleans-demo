using OrleansGrainInterface;

namespace OrleansSilo;

class ServerSettings
{
    public ClusteringType ClusteringType { get; set; }
    public string? AzureStorageConnectionString { get; set; }
    public string? MsSqlConnectionString { get; set; }
}
