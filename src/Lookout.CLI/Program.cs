using Lookout.Application.Interfaces;
using Lookout.CLI.Commands;
using Lookout.CLI.Commands.Devices;
using Lookout.CLI.Commands.Incident;
using Lookout.CLI.Commands.Metrics;
using Lookout.CLI.Infrastructure;
using Lookout.Simulation;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Spectre.Console.Cli;

Log.Logger = new LoggerConfiguration()
    .WriteTo.File("logs/lookout.log", rollingInterval: RollingInterval.Day)
    .CreateBootstrapLogger();

try
{
    var services = new ServiceCollection();
    services.AddLogging(builder => builder.AddSerilog(dispose: true));
    services.AddSingleton<IDeviceRepository, SimulatedDeviceRepository>();
    services.AddSingleton<IMetricsProvider, SimulatedMetricsProvider>();
    services.AddSingleton<IIncidentRepository, SimulatedIncidentRepository>();


    var registrar = new TypeRegistrar(services);
    var app = new CommandApp(registrar);

    app.Configure(config =>
    {
        config.SetApplicationName("lookout");
        config.SetApplicationVersion("2.0.0");

        config.AddBranch("devices", devices =>
        {
            devices.SetDescription("Manage monitored devices.");
            devices.AddCommand<ListDevicesCommand>("list")
                .WithDescription("List all monitored devices.")
                .WithExample("devices", "list")
                .WithExample("devices", "list", "--format", "json");
            devices.AddCommand<AddDeviceCommand>("add")
                .WithDescription("Add a new device.")
                .WithExample("devices", "add", "--name", "Router-B", "--ip", "192.168.1.5", "--type", "Router");
        });
        
        config.AddBranch("metrics", metrics =>
        {
            metrics.SetDescription("View device metrics.");
            metrics.AddCommand<GetMetricsCommand>("get")
                .WithDescription("Get metrics for a device.")
                .WithExample("metrics", "get", "router-a")
                .WithExample("metrics", "get", "router-a", "--watch");
        });     
  
        config.AddBranch("incidents", incidents =>
        {
            incidents.SetDescription("Manage incidents.");
            incidents.AddCommand<ListIncidentsCommand>("list")
                .WithDescription("List all incidents.")
                .WithExample("incidents", "list", "--status", "open");
            incidents.AddCommand<CreateIncidentCommand>("create")
                .WithDescription("Create a new incident.")
                .WithExample("incidents", "create", "--title", "High CPU", "--device", "Router-A");
        });   
        
        config.AddCommand<DashboardCommand>("dashboard")
            .WithDescription("Open the interactive TUI dashboard.")
            .WithExample("dashboard");


        config.AddCommand<PingCommand>("ping")
            .WithDescription("Ping a device.")
            .WithExample("ping", "router-a");

    });

    return await app.RunAsync(args);
}
catch (Exception ex)
{
    Log.Fatal(ex, "Lookout terminated unexpectedly.");
    return 1;
}
finally
{
    await Log.CloseAndFlushAsync();
}
