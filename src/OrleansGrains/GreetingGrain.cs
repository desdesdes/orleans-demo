using Microsoft.Extensions.Logging;
using Orleans;
using OrleansGrainInterface;

namespace OrleansGrains;

public class GreetingGrain : Grain, IGreetingGrain, IRemindable
{
    private readonly ILogger _logger;
    private IGrainReminder? _reminder;

    public GreetingGrain(ILogger<GreetingGrain> logger)
    {
        _logger = logger;
    }

    public int Counter { get; set; }

    public Task<string> SayHello(string name)
    {
        return Task.FromResult($"Hello from Orleans, {name}, call: {Counter++}, machine: {Environment.MachineName}");
    }

    public override async Task OnActivateAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Grain activated: {GrainKey}", this.GetPrimaryKey());

        _reminder = await this.RegisterOrUpdateReminder("MyReminder", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(1));

        await base.OnActivateAsync(cancellationToken);
    }

    public override async Task OnDeactivateAsync(DeactivationReason reason, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Grain deactivated: {GrainKey}, {Reason}", this.GetPrimaryKey(), reason);
        await base.OnDeactivateAsync(reason, cancellationToken);
    }

    public async Task ReceiveReminder(string reminderName, TickStatus status)
    {
        _logger.LogInformation("ReceiveReminder: {GrainKey}, {reminderName}, {status}", this.GetPrimaryKey(), reminderName, status);
    }
}
