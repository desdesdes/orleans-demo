using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Orleans.Configuration;

namespace OrleansSilo;

internal class Program
{
    static async Task Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        builder.Services.Configure<ServerSettings>(builder.Configuration);
        var settings = builder.Configuration.Get<ServerSettings>()!;

        builder.UseOrleans(siloBuilder =>
        {
            siloBuilder.Configure<ClusterOptions>(options =>
            {
                options.ClusterId = "my-first-cluster";
                options.ServiceId = "SampleApp";
            });

            siloBuilder.AddActivityPropagation();
            siloBuilder.ConfigureEndpoints(siloPort: 11111, gatewayPort: 10400);

            siloBuilder.Configure<GrainCollectionOptions>(options =>
            {
                // Set the value of CollectionAge to 1 minutes for all grain
                options.CollectionAge = TimeSpan.FromMinutes(2);

                //// Override the value of CollectionAge to 5 minutes for MyGrainImplementation
                //options.ClassSpecificCollectionAge[typeof(MyGrainImplementation).FullName] =
                //    TimeSpan.FromMinutes(5);
            });

            if (settings.ClusteringType == OrleansGrainInterface.ClusteringType.MsSql)
            {
                siloBuilder.UseAdoNetClustering(options =>
                {
                    options.Invariant = "Microsoft.Data.SqlClient";
                    options.ConnectionString = settings.MsSqlConnectionString;
                });
            }
            else if (settings.ClusteringType == OrleansGrainInterface.ClusteringType.AzureStorage)
            {
                siloBuilder.UseAzureStorageClustering(options => options.TableServiceClient = new(settings.AzureStorageConnectionString));
            }
            else
            {
                siloBuilder.UseLocalhostClustering();
            }
        });

        using IHost host = builder.Build();

        await host.RunAsync();
    }
}
