using Orleans;

namespace OrleansGrainInterface;

public interface IGreetingGrain : IGrainWithGuidKey
{
    Task<string> SayHello(string name);
}
