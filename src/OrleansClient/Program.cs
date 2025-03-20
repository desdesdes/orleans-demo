using Microsoft.Extensions.Hosting;
using Orleans.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Orleans.Configuration;
using System.Diagnostics;
using OrleansGrainInterface.Services;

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

        var builder = Host.CreateApplicationBuilder(args);

        builder.Services.Configure<ClientSettings>(builder.Configuration);
        var settings = builder.Configuration.Get<ClientSettings>()!;

        builder.UseOrleansClient(clientBuilder =>
        {
            clientBuilder.Configure<ClusterOptions>(options =>
            {
                options.ClusterId = "my-first-cluster";
                options.ServiceId = "SampleApp";
            });
            clientBuilder.AddActivityPropagation();

            if (settings.ClusteringType == OrleansGrainInterface.ClusteringType.MsSql)
            {
                clientBuilder.UseAdoNetClustering(options =>
                {
                    options.Invariant = "Microsoft.Data.SqlClient";
                    options.ConnectionString = settings.MsSqlConnectionString;
                });
            }
            else if (settings.ClusteringType == OrleansGrainInterface.ClusteringType.AzureStorage)
            {
                clientBuilder.UseAzureStorageClustering(options => options.TableServiceClient = new(settings.AzureStorageConnectionString));

            }
            else
            {
                clientBuilder.UseLocalhostClustering();
            }
        });

        builder.Services.AddHostedService<RunnerService>(); // also runs the service

        using IHost host = builder.Build();

        await host.RunAsync();
    }
}
