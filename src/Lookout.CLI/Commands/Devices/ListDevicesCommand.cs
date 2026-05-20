using System.ComponentModel;
using Lookout.Application.Interfaces;
using Lookout.CLI.Extensions;
using Lookout.Domain.Enums;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Lookout.CLI.Commands.Devices;

public sealed class ListDevicesCommand : AsyncCommand<ListDevicesCommand.Settings>
{
    private readonly IDeviceRepository _devices;

    public ListDevicesCommand(IDeviceRepository devices) => _devices = devices;
    
    public sealed class Settings : CommandSettings
    {
        [CommandOption("--format <FORMAT>")]
        [Description("Output format: table or json")]
        [DefaultValue("table")]
        public string Format { get; set; } = "table";
    }

    protected override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        var devices = await _devices.GetAllAsync();
        var table = new Table()
            .Border(TableBorder.Rounded)
            .Expand()
            .AddColumn(new TableColumn("[grey]Name[/]"))
            .AddColumn(new TableColumn("[grey]Type[/]").Centered())
            .AddColumn(new TableColumn("[grey]IP Address[/]").Centered())
            .AddColumn(new TableColumn("[grey]Status[/]").Centered());

        foreach (var device in devices)
        {
            table.AddRow($"[blue]{device.Name}[/]", device.Type.ToString(), device.IpAddress, device.Status.ToMarkup());
        }
        
        /*table.AddRow("[blue]Router-A[/]", "Router", "192.168.1.1", "[green]Online[/]");
        table.AddRow("[blue]Switch-B[/]", "Switch", "192.168.1.2", "[green]Online[/]");
        table.AddRow("[blue]Server-C[/]", "Server", "192.168.1.3", "[red]Offline[/]");*/

        AnsiConsole.Write(table);
        return 0;

    }
}