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
                // Set the value of CollectionAge to 2 minutes for all grain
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
                siloBuilder.AddAdoNetGrainStorageAsDefault(options =>
                {
                    options.Invariant = "Microsoft.Data.SqlClient";
                    options.ConnectionString = settings.MsSqlConnectionString;
                });
                siloBuilder.UseAdoNetReminderService(options =>
                {
                    options.Invariant = "Microsoft.Data.SqlClient";
                    options.ConnectionString = settings.MsSqlConnectionString;
                });
            }
            else if (settings.ClusteringType == OrleansGrainInterface.ClusteringType.AzureStorage)
            {
                siloBuilder.UseAzureStorageClustering(options => options.TableServiceClient = new(settings.AzureStorageConnectionString));
                siloBuilder.AddAzureTableGrainStorageAsDefault(options => options.TableServiceClient = new(settings.AzureStorageConnectionString));
                siloBuilder.UseAzureTableReminderService(options => options.TableServiceClient = new(settings.AzureStorageConnectionString));
            }
            else
            {
                siloBuilder.UseLocalhostClustering();
                siloBuilder.AddMemoryGrainStorageAsDefault();
                siloBuilder.UseInMemoryReminderService();
            }
        });

        using IHost host = builder.Build();

        await host.RunAsync();
    }
}
