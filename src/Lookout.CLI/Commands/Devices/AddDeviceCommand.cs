using System.ComponentModel;
using Lookout.Application.Interfaces;
using Lookout.Domain.Entities;
using Lookout.Domain.Enums;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Lookout.CLI.Commands.Devices;

public sealed class AddDeviceCommand : AsyncCommand<AddDeviceCommand.Settings>
{
    private readonly IDeviceRepository _devices;

    public AddDeviceCommand(IDeviceRepository devices)
    {
        _devices = devices;
    }
    public sealed class Settings : CommandSettings
    {
        [CommandOption("--name <NAME>")]
        [Description("Device name.")]
        public string Name { get; set; } = string.Empty;

        [CommandOption("--ip <IP>")]
        [Description("IP address.")]
        public string IpAddress { get; set; } = string.Empty;
        
        [CommandOption("--type <TYPE>")]
        [Description("Device type: Router, Switch, Server, Firewall.")]
        [DefaultValue("Server")]
        public string Type { get; set; } = "Server";
        
        
    }

    protected override ValidationResult Validate(CommandContext context, Settings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.Name))
            return ValidationResult.Error("--name is required.");
        if (string.IsNullOrWhiteSpace(settings.IpAddress))
            return ValidationResult.Error("--ip is required.");
        if (!Enum.TryParse<DeviceType>(settings.Type, ignoreCase: true, out _))
            return ValidationResult.Error($"Unknown device type '{settings.Type}'. Valid: Router, Switch, Server, Firewall.");
        return ValidationResult.Success();

    }

    protected override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        var device = new Device
        {
            Name      = settings.Name,
            IpAddress = settings.IpAddress,
            Type      = Enum.Parse<DeviceType>(settings.Type, ignoreCase: true),
            Status    = DeviceStatus.Online
        };

        await _devices.AddAsync(device);
        AnsiConsole.MarkupLine($"[green]Device '{device.Name}' added.[/]");
        return 0;
    }

    
}