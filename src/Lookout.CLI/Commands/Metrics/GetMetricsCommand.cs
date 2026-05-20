using System.ComponentModel;
using Lookout.Application.Interfaces;
using Lookout.Domain.Entities;
using Org.BouncyCastle.Asn1.Cms;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Lookout.CLI.Commands.Metrics;

public sealed class GetMetricsCommand : AsyncCommand<GetMetricsCommand.Settings>
{
    private readonly IMetricsProvider _metrics;

    public GetMetricsCommand(IMetricsProvider metrics)
    {
        _metrics = metrics;
    }

    public sealed class Settings : CommandSettings
    {
        [CommandArgument(0, "<device>")]
        [Description("Device name to query")]
        public string DeviceName { get; set; } = string.Empty;
        
        [CommandOption("--watch")]
        [Description("Refresh metrics every 2 seconds.")]
        public bool Watch { get; set; }

    }

    
    protected override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        if (!settings.Watch)
        {
            var metric = await _metrics.GetMetricsAsync(settings.DeviceName);
            AnsiConsole.Write(BuildTable(metric));
            return 0;
        }
        
        await AnsiConsole.Live(BuildTable(await _metrics.GetMetricsAsync(settings.DeviceName)))
            .StartAsync(async ctx =>
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    var metric = await _metrics.GetMetricsAsync(settings.DeviceName);
                    ctx.UpdateTarget(BuildTable(metric));
                    ctx.Refresh();
                    await Task.Delay(2000, cancellationToken).ConfigureAwait(false);
                }
            });
        return 0;
    }

    private static Table BuildTable(Metric metric)
    {
        var uptime = TimeSpan.FromSeconds(metric.UptimeSeconds);
        
        return new Table()
            .Border(TableBorder.Rounded)
            .Expand()
            .Title($"[blue]{metric.DeviceName}[/] - {metric.Timestamp:HH:mm:ss zz} UTC")
            .AddColumn("[grey]Metric[/]")
            .AddColumn("[grey]Value[/]")
            .AddRow("CPU",    $"{metric.CpuPercent}%")
            .AddRow("Memory", $"{metric.MemoryPercent}%")
            .AddRow("Uptime", $"{uptime.Days}d {uptime.Hours}h {uptime.Minutes}m");
    }
}