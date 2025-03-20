using Microsoft.Extensions.Logging;
using Orleans;
using Orleans.Placement;
using OrleansGrainInterface;

namespace OrleansGrains;

[Immovable]
[KeepAlive]
public class ProfitImmovableState : Grain, IProfitImmovableState
{
    public ProfitImmovableState(ILogger<ProfitImmovableState> logger)
    {
        _logger = logger;
    }

    string? _state;
    private readonly ILogger _logger;

    public Task<string?> GetData()
    {
        return Task.FromResult(_state);
    }

    public Task SetData(string? state)
    {
        _state = state;
        return Task.CompletedTask;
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
