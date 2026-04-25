using System.ComponentModel;
using NightDrive.Core.Device.Models;
using Spectre.Console;

namespace NightDrive.NightDriver.Formatters;

public static class WirelessDeviceTableFormatter
{
    
    public static Table Format(IEnumerable<WirelessDeviceModel> devices)
    {
        var table = new Table();
        table.AddColumn("Name");
        table.AddColumn("Description");
        table.AddColumn("MAC Address");
        table.AddColumn("Status");
        table.AddColumn("Received Packets");
        table.AddColumn("Dropped Packets");

        foreach (var device in devices)
        {
            var status = device.IsStarted ? "[green]Active[/]" : "[red]Stopped[/]";
            var macAddress = device.MacAddress?.ToString() ?? "N/A";

            table.AddRow(
                device.Name,
                device.Description,
                macAddress,
                status,
                device.ReceivedPackets.ToString(),
                device.DroppedPackets.ToString()
            );
        }

        return table;
    }
}