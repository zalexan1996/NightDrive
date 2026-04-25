using Microsoft.Extensions.Hosting;
using NightDrive.Core.Device.Interfaces;
using Spectre.Console;

namespace NightDrive.NightDriver.Services;

public class PacketExportService(IPacketSink packetSink, NightDriveHQHttpClient http) : BackgroundService
{

    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            var entries = packetSink.Pop();

            if (entries.Count > 0)
            {
                if (!await http.SendPackets(entries))
                {
                    AnsiConsole.MarkupLine("[red]HTTP POST failed, preserving cache.[/]");
                    packetSink.Push(entries);
                }
            }
            
            await Task.Delay(5000, cancellationToken);
        }
    }
}