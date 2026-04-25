using System.Net.Http.Json;
using NightDrive.Common.Configuration;
using NightDrive.Core.Device.Models;
using Spectre.Console;

namespace NightDrive.NightDriver.Services;

public class NightDriveHQHttpClient(HttpClient client)
{
    public async Task<bool> SendPackets(ICollection<PacketModel> packets)
    {
        var msg = new HttpRequestMessage()
        {
            Method = HttpMethod.Post,
            RequestUri = new Uri(NightDriveConstants.HQAddress + "/packet"),
            Content = JsonContent.Create(packets)
        };

        try
        {
            var response = await client.SendAsync(msg);
            return response.IsSuccessStatusCode;
        }
        catch (Exception e)
        {
            AnsiConsole.MarkupLine($"[red]{e.Message}[/]");
            return false;
        }

    }
}