using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Orleans;
using OrleansGrainInterface;

namespace OrleansGrainInterface.Services;

public class RunnerService : BackgroundService
{
    private readonly IGrainFactory _factory;
    private readonly ILogger _log;

    public bool _running { get; set; }

    public RunnerService(ILogger<RunnerService> log, IGrainFactory factory)
    {
        _log = log;
        _factory = factory;
        _log.LogInformation("RunnerService created");
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var grain = _factory.GetGrain<IGreetingGrain>(Guid.Empty);

        while (!stoppingToken.IsCancellationRequested)
        {
            var response = await grain.SayHello("Gutemberg");
            Console.WriteLine($"[{DateTime.UtcNow}] - {response}");

            await Task.Delay(1000);
        }

        _log.LogInformation("RunnerService stopped");
    }
}
