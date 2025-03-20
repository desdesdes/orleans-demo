using Orleans;
using OrleansGrainInterface;

namespace OrleansGrains;

public class GreetingGrain : Grain, IGreetingGrain
{
    public int Counter { get; set; }

    public Task<string> SayHello(string name)
    {
        return Task.FromResult($"Hello from Orleans, {name}, call: {Counter++}");
    }
}
