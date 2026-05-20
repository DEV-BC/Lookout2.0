using Lookout.Application.Interfaces;
using Lookout.CLI.Dashboard;
using Spectre.Console.Cli;

namespace Lookout.CLI.Commands;

public sealed class DashboardCommand : AsyncCommand<DashboardCommand.Settings>
{
    private readonly IDeviceRepository _devices;
    private readonly IMetricsProvider _metrics;
    private readonly IIncidentRepository _incidents;

    public DashboardCommand(
        IDeviceRepository devices,
        IMetricsProvider metrics,
        IIncidentRepository incidents)
    {
        _devices   = devices;
        _metrics   = metrics;
        _incidents = incidents;
    }

    public sealed class Settings : CommandSettings { }

    protected override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        var view = new DashboardView(_devices, _metrics, _incidents);
        await view.RunAsync(cancellationToken);
        return 0;
    }
}
