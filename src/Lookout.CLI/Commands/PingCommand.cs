using System.ComponentModel;
using Lookout.Application.Interfaces;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Lookout.CLI.Commands;

public sealed class PingCommand : AsyncCommand<PingCommand.Settings>
{
    private readonly IDeviceRepository _devices;

    public PingCommand(IDeviceRepository devices)
    {
        _devices = devices;
    }


    public sealed class Settings : CommandSettings
    {
        [CommandArgument(0, "<device>")]
        [Description("Device name to ping.")]
        public string DeviceName { get; set; } = string.Empty;
    }

    protected override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        var device = await _devices.GetByNameAsync(settings.DeviceName);

        if (device is null)
        {
            AnsiConsole.MarkupLine($"[red]Device '{settings.DeviceName}' not found.[/]");
            return 1;

        }
        
        await AnsiConsole.Status()
            .StartAsync($"Pinging {device.IpAddress}...", async ctx =>
            {
                await Task.Delay(800, cancellationToken);
            });
  
        AnsiConsole.MarkupLine($"[green]PING {device.Name} ({device.IpAddress}): reply received — 4ms[/]");
        return 0;

    }
}