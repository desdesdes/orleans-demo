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

        await RunMe();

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
        var bartGrain = _factory.GetGrain<IPerson>(1);
        var observer = _factory.CreateObjectReference<INameChangeObserver>(new NameChangeObserver());
        await bartGrain.RegisterForNameChange(observer);

        var tasks = new List<Task>
        {
            bartGrain.ChangeName("Bart"),
            bartGrain.ChangeName("Bart Simpson"),
            bartGrain.ChangeName("Bart Simpson Jr."),
            bartGrain.ChangeName("Bart Simpson III"),
            bartGrain.ChangeName("Bart Simpson IV"),
        };

        await Task.WhenAll(tasks);
    }
}
