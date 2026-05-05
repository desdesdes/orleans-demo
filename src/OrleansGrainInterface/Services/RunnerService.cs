using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Orleans;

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
        RunMe();
        //while (!stoppingToken.IsCancellationRequested)
        //{
        //    try
        //    {
        //        await RunMe();
        //    }
        //    catch (Exception ex)
        //    {
        //        _log.LogError(ex, $"Error in RunnerService: {ex.Message}");
        //    }
        //}

        _log.LogInformation("RunnerService stopped");
    }

    private async Task RunMe()
    {
        var grain = _factory.GetGrain<IGreetingGrain>(Guid.Empty);

        var response = await grain.SayHello("Gutemberg");
        Console.WriteLine($"[{DateTime.UtcNow}] - {response}");

        await Task.Delay(1000);
    }
}
