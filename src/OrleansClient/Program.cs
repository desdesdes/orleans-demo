using Microsoft.Extensions.Hosting;
using Orleans.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Orleans.Configuration;
using OrleansSilo;
using System.Diagnostics;

namespace OrleansClient;

internal class Program
{
    static async Task Main(string[] args)
    {
        if (Debugger.IsAttached)
        {
            Console.WriteLine("Hit enter to start");
            Console.ReadLine();
        }

        const string connectionString = "DefaultEndpointsProtocol=https;AccountName=bvrorleansdemo;AccountKey=SjrPOPRgPrfFZQRCak9No1ddRPzkREdzEfoNhH/5DO4ovmyJ82/icSSeahuvfkP//HWCDEU71Tmp+AStneC9QQ==;EndpointSuffix=core.windows.net";

        var builder = Host.CreateApplicationBuilder(args);

        builder.Services.Configure<ClientSettings>(builder.Configuration);
        var settings = builder.Configuration.Get<ClientSettings>()!;

        builder.UseOrleansClient(clientBuilder =>
        {
            if (settings.UseLocalhostClustering)
            {
                clientBuilder.UseLocalhostClustering();
            }
            else
            {
                clientBuilder.Configure<ClusterOptions>(options =>
                {
                    options.ClusterId = "my-first-cluster";
                    options.ServiceId = "SampleApp";
                });

                clientBuilder.UseAzureStorageClustering(options => options.TableServiceClient = new(connectionString));
                clientBuilder.AddActivityPropagation();
            }
        });

        builder.Services.AddHostedService<RunnerService>(); // also runs the service

        using IHost host = builder.Build();

        await host.RunAsync();
    }
}
