using System.ComponentModel;
using System.Diagnostics;
using Lookout.Application.Interfaces;
using Lookout.Domain.Enums;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Lookout.CLI.Commands.Incident;

public sealed class CreateIncidentCommand : AsyncCommand<CreateIncidentCommand.Settings>
{
    private readonly IIncidentRepository _incidents;

    public CreateIncidentCommand(IIncidentRepository incidents) => _incidents = incidents;


    public sealed class Settings : CommandSettings
    {
        [CommandOption("--title <TITLE>")]
        [Description("Incident title.")]
        public string Title { get; set; } = string.Empty;

        [CommandOption("--device <DEVICE>")]
        [Description("Device name associated with this incident.")]
        public string DeviceName { get; set; } = string.Empty;


    }

    protected override ValidationResult Validate(CommandContext context, Settings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.Title))
            return ValidationResult.Error("--title is required.");
        if (string.IsNullOrWhiteSpace(settings.DeviceName))
            return ValidationResult.Error("--device is required.");
        return ValidationResult.Success();
    }


    protected override async Task<int> ExecuteAsync(CommandContext context, Settings settings,
        CancellationToken cancellationToken)
    {
        var incident = new Domain.Entities.Incident
        {
            Title = settings.Title,
            DeviceName = settings.DeviceName,
            Status = IncidentStatus.Open,
            CreatedAt = DateTime.UtcNow
        };

        await _incidents.AddAsync(incident);
        AnsiConsole.MarkupLine($"[green]Incident #{incident.Id} created.[/]");
        return 0;
    }
}