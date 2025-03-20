using Orleans;

namespace OrleansGrainInterface;

public interface IProfitImmovableState : IGrainWithGuidKey
{
    Task SetData(string? name);
    Task<string?> GetData();
}
