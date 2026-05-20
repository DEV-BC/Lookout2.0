using System.ComponentModel;
using Lookout.Application.Interfaces;
using Lookout.Domain.Enums;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Lookout.CLI.Commands.Incident;

public sealed class ListIncidentsCommand : AsyncCommand<ListIncidentsCommand.Settings>
  {
      private readonly IIncidentRepository _incidents;
  
      public ListIncidentsCommand(IIncidentRepository incidents) => _incidents = incidents;

      public sealed class Settings : CommandSettings
      {
          [CommandOption("--status <STATUS>")]
          [Description("Filter by status: Open, Investigating, Resolved.")]
          public string? Status { get; set; }
      }

      protected override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
      {
          var incidents = await _incidents.GetAllAsync();

          if (!string.IsNullOrWhiteSpace(settings.Status) &&
              Enum.TryParse<IncidentStatus>(settings.Status, ignoreCase: true, out var filter))
          {
              incidents = incidents.Where(i => i.Status == filter);
          }
  
          var table = new Table()
              .Border(TableBorder.Rounded)
              .Expand()
              .AddColumn(new TableColumn("[grey]ID[/]").Centered())
              .AddColumn(new TableColumn("[grey]Title[/]").LeftAligned())
              .AddColumn(new TableColumn("[grey]Device[/]").Centered())
              .AddColumn(new TableColumn("[grey]Status[/]").Centered())
              .AddColumn(new TableColumn("[grey]Created[/]").Centered());

          foreach (var incident in incidents)
          {
              var status = incident.Status switch
              {
                  IncidentStatus.Open         => "[red]Open[/]",
                  IncidentStatus.Investigating => "[yellow]Investigating[/]",
                  IncidentStatus.Resolved     => "[green]Resolved[/]",
                  _                          => incident.Status.ToString()
              };

              table.AddRow(
                  incident.Id.ToString(),
                  incident.Title,
                  $"[blue]{incident.DeviceName}[/]",
                  status,
                  incident.CreatedAt.ToString("yyyy-MM-dd HH:mm"));
          }
  
          AnsiConsole.Write(table);
          return 0;
      }
  }
