using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Orleans.Configuration;
using Orleans.Hosting;

namespace OrleansSilo;

internal class Program
{
    static async Task Main(string[] args)
    {
        const string connectionString = "DefaultEndpointsProtocol=https;AccountName=bvrorleansdemo;AccountKey=SjrPOPRgPrfFZQRCak9No1ddRPzkREdzEfoNhH/5DO4ovmyJ82/icSSeahuvfkP//HWCDEU71Tmp+AStneC9QQ==;EndpointSuffix=core.windows.net";

        var builder = Host.CreateApplicationBuilder(args);

        builder.Services.Configure<ServerSettings>(builder.Configuration);
        var settings = builder.Configuration.Get<ServerSettings>()!;

        builder.UseOrleans(siloBuilder =>
        {
            if (settings.UseLocalhostClustering)
            {
                siloBuilder.UseLocalhostClustering();
            }
            else
            {
                siloBuilder.Configure<ClusterOptions>(options =>
                {
                    options.ClusterId = "my-first-cluster";
                    options.ServiceId = "SampleApp";
                });

                siloBuilder.UseAzureStorageClustering(options => options.TableServiceClient = new(connectionString));
                siloBuilder.AddActivityPropagation();
                siloBuilder.ConfigureEndpoints(siloPort: 11111, gatewayPort: 10400);
            }
        });

        builder.Services.AddHostedService<RunnerService>(); // also runs the service

        using IHost host = builder.Build();

        await host.RunAsync();
    }
}
