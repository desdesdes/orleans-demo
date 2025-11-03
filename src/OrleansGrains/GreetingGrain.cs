using Microsoft.Extensions.Logging;
using Orleans;
using OrleansGrainInterface;

namespace OrleansGrains;

public class GreetingGrain : Grain, IGreetingGrain
{
    private readonly ILogger _logger;

    public GreetingGrain(ILogger<GreetingGrain> logger)
    {
        _logger = logger;
    }

    public int Counter { get; set; }

    public Task<string> SayHello(string name)
    {
        return Task.FromResult($"Hello from Orleans, {name}, call: {Counter++}, machine: {Environment.MachineName}");
    }

    public override Task OnActivateAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Grain activated: {GrainKey}", this.GetPrimaryKey());
        return base.OnActivateAsync(cancellationToken);
    }

    public override Task OnDeactivateAsync(DeactivationReason reason, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Grain deactivated: {GrainKey}, {Reason}", this.GetPrimaryKey(), reason);
        return base.OnDeactivateAsync(reason, cancellationToken);
    }
}
