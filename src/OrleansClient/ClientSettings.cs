using OrleansGrainInterface;

namespace OrleansClient;

class ClientSettings
{
    public ClusteringType ClusteringType { get; set; }
    public string? AzureStorageConnectionString { get; set; }
    public string? MsSqlConnectionString { get; set; }
}
