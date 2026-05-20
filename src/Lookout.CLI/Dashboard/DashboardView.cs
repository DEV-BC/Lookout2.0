using Lookout.Application.Interfaces;
using Lookout.CLI.Extensions;
using Lookout.Domain.Enums;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Lookout.CLI.Dashboard;

public class DashboardView
  {
      private readonly IDeviceRepository _devices;
      private readonly IMetricsProvider _metrics;
      private readonly IIncidentRepository _incidents;

      private ActivePanel _activePanel = ActivePanel.Devices;
  
      public DashboardView(
          IDeviceRepository devices,
          IMetricsProvider metrics,
          IIncidentRepository incidents)
      {
          _devices   = devices;
          _metrics   = metrics;
          _incidents = incidents;
      }

      public async Task RunAsync(CancellationToken cancellationToken)
      {
          var deviceCache = (await _devices.GetAllAsync()).ToList();

          var layout = new Layout("Root")
              .SplitRows(
                  new Layout("Header").Size(3),
                  new Layout("Body").SplitColumns(
                      new Layout("Sidebar").Size(28),
                      new Layout("Main")
                  ),
                  new Layout("Footer").Size(3)
              );

          // Every section must have content before the first Refresh
          layout["Header"].Update(RenderHeader());
          layout["Sidebar"].Update(RenderSidebar(deviceCache));
          layout["Main"].Update(new Panel(new Markup("[grey]Loading...[/]")).Expand());
          layout["Footer"].Update(RenderFooter());

          await AnsiConsole.Live(layout)
              .AutoClear(false)
              .StartAsync(async ctx =>
              {
                  var lastDataRefresh = DateTime.MinValue;

                  while (!cancellationToken.IsCancellationRequested)
                  {
                      var keyPressed = false;
                      while (Console.KeyAvailable)
                      {
                          var key = Console.ReadKey(intercept: true);
                          HandleKey(key);
                          keyPressed = true;
                      }

                      var shouldRefresh = keyPressed || (DateTime.UtcNow - lastDataRefresh).TotalSeconds >= 2;
  
                      if (shouldRefresh) 
                      {
                          deviceCache = (await _devices.GetAllAsync()).ToList();

                          layout["Header"].Update(RenderHeader());
                          layout["Sidebar"].Update(RenderSidebar(deviceCache));
                          layout["Main"].Update(await RenderMainAsync(deviceCache));
                          layout["Footer"].Update(RenderFooter());
  
                          ctx.Refresh();
                          lastDataRefresh = DateTime.UtcNow;
                      }

                      await Task.Delay(100, cancellationToken).ConfigureAwait(false);
                  }

              });
      }

      private void HandleKey(ConsoleKeyInfo key)
      {
          _activePanel = key.Key switch
          {
              ConsoleKey.F1 => ActivePanel.Devices,
              ConsoleKey.F2 => ActivePanel.Metrics,
              ConsoleKey.F3 => ActivePanel.Incidents,
              _             => _activePanel
          };
      }

      private IRenderable RenderHeader()
      {
          var d = _activePanel == ActivePanel.Devices ? "[white on blue] F1 Devices [/]" : "[grey]F1 Devices[/]";
          var m = _activePanel == ActivePanel.Metrics ? "[white on blue] F2 Metrics [/]" : "[grey]F2 Metrics[/]";
          var i = _activePanel == ActivePanel.Incidents ? "[white on blue] F3 Incidents [/]" : "[grey]F3 Incidents[/]";

          return new Panel(new Markup($"[bold white]LOOKOUT[/] [grey]v2.0[/]    {d}  {m}  {i}"))
              .Expand()
              .Border(BoxBorder.Heavy);
      }

      private static IRenderable RenderSidebar(IReadOnlyList<Domain.Entities.Device> devices)
      {
          var table = new Table()
              .Border(TableBorder.Rounded)
              .Expand()
              .AddColumn(new TableColumn("[grey]Devices[/]").LeftAligned());

          foreach (var device in devices)
          {
              var dot = device.Status switch
              {
                  DeviceStatus.Online   => "[green]●[/]",
                  DeviceStatus.Offline  => "[red]●[/]",
                  DeviceStatus.Degraded => "[yellow]●[/]",
                  _                    => "○"
              };

              table.AddRow($"{dot} [blue]{device.Name}[/]");
          }

          return table;
      }

      private async Task<IRenderable> RenderMainAsync(IReadOnlyList<Domain.Entities.Device> devices)
      {
          return _activePanel switch
          {
              ActivePanel.Devices   => RenderDevicesPanel(devices),
              ActivePanel.Metrics   => await RenderMetricsPanelAsync(devices),
              ActivePanel.Incidents => await RenderIncidentsPanelAsync(),
              _                    => new Panel(new Markup("[grey]Select a panel.[/]")).Expand()
          };
      }
  
      private static IRenderable RenderDevicesPanel(IReadOnlyList<Domain.Entities.Device> devices)
      {
          var table = new Table()
              .Border(TableBorder.Rounded)
              .Expand()
              .AddColumn(new TableColumn("[grey]Name[/]").LeftAligned())
              .AddColumn(new TableColumn("[grey]Type[/]").Centered())
              .AddColumn(new TableColumn("[grey]IP Address[/]").Centered())
              .AddColumn(new TableColumn("[grey]Status[/]").Centered());

          foreach (var device in devices)
          {
              table.AddRow(
                  $"[blue]{device.Name}[/]",
                  device.Type.ToString(),
                  device.IpAddress,
                  device.Status.ToMarkup());
          }
  
          return table;
      }

      private async Task<IRenderable> RenderMetricsPanelAsync(IReadOnlyList<Domain.Entities.Device> devices)
      {
          var table = new Table()
              .Border(TableBorder.Rounded)
              .Expand()
              .AddColumn(new TableColumn("[grey]Device[/]").LeftAligned())
              .AddColumn(new TableColumn("[grey]CPU[/]").Centered())
              .AddColumn(new TableColumn("[grey]Memory[/]").Centered())
              .AddColumn(new TableColumn("[grey]Uptime[/]").Centered());

          foreach (var device in devices)
          {
              var metric = await _metrics.GetMetricsAsync(device.Name);
              var uptime = TimeSpan.FromSeconds(metric.UptimeSeconds);

              table.AddRow(
                  $"[blue]{device.Name}[/]",
                  $"{metric.CpuPercent}%",
                  $"{metric.MemoryPercent}%",
                  $"{uptime.Days}d {uptime.Hours}h {uptime.Minutes}m");
          }
  
          return table;
      }

      private async Task<IRenderable> RenderIncidentsPanelAsync()                                                                
      {
          var incidents = (await _incidents.GetAllAsync()).ToList();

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
                  IncidentStatus.Open          => "[red]Open[/]",
                  IncidentStatus.Investigating => "[yellow]Investigating[/]",
                  IncidentStatus.Resolved      => "[green]Resolved[/]",
                  _                           => incident.Status.ToString()
              };

              table.AddRow(
                  incident.Id.ToString(),
                  incident.Title,
                  $"[blue]{incident.DeviceName}[/]",
                  status,
                  incident.CreatedAt.ToString("HH:mm"));
          }
  
          return table;
      }

      private static IRenderable RenderFooter()
      {
          return new Panel(
                  new Markup("[grey]Ctrl+C Exit  |  F1 Devices  |  F2 Metrics  |  F3 Incidents[/]"))
              .Expand()
              .Border(BoxBorder.Heavy);
      }
  }
