using Lookout.Domain.Enums;

namespace Lookout.CLI.Extensions;

public static class DeviceStatusExtensions
{
    public static string ToMarkup(this DeviceStatus status) => status switch
    {
        DeviceStatus.Online => "[green]Online[/]",
        DeviceStatus.Offline => "[red]Offline[/]",
        DeviceStatus.Degraded => "[yellow]Degraded[/]",
        _ => status.ToString()
    };
}