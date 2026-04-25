using Mediator.Net;
using Microsoft.Extensions.Hosting;
using NightDrive.Common.Models;
using NightDrive.Core.Device.Commands;
using NightDrive.Core.Device.Interfaces;
using NightDrive.Core.Device.Models;
using NightDrive.Core.Device.Queries;
using NightDrive.NightDriver.Formatters;
using Spectre.Console;

namespace NightDrive.NightDriver;

public class ConsoleDriver(IMediator mediator, IPacketSink packetSink) : BackgroundService
{
    private readonly string[] EXIT_KEYWORDS = ["exit", "quit", "end"];
    private string[] input = [];

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        AnsiConsole.MarkupLine("[green]Welcome to NightDrive[/]");
        AnsiConsole.MarkupLine("[yellow]Type help for guidance[/]\n\n");
        
        do
        {
            try
            {
                input = Prompt();

                if (ShouldShowHelp)
                {
                    ShowHelp();
                }
                else if (ShouldListDevice)
                {
                    await HandleDeviceList();
                }
                else if (ShouldStartScan)
                {
                    await HandleStartScan();
                }
                else if (ShouldStopScan)
                {
                    await HandleStopScan();
                }

            }
            catch (Exception e)
            {
                AnsiConsole.MarkupLine($"[red]ERROR: {e.Message}[/]");
            }
        } while(!ShouldQuit);
    }

    private bool ShouldQuit => input.Length > 0 && EXIT_KEYWORDS.Contains(input[0].ToLower());
    private bool ShouldListDevice => input.Length == 2 && input[0].ToLower() == "device" && input[1].ToLower() == "list";
    private bool ShouldStartScan => input.Length == 2 && input[0].ToLower() == "device" && input[1].ToLower() == "start-scan";
    private bool ShouldStopScan => input.Length == 2 && input[0].ToLower() == "device" && input[1].ToLower() == "stop-scan";
    private bool ShouldShowHelp => input.Length == 1 && input[0].ToLower() == "help";

    private void ShowHelp()
    {
        var table = new Table()
        .AddColumns("Command", "Description")
        .AddRow("help", "Shows this message")
        .AddRow("device list", "Lists all available Wireless adapters")
        .AddRow("device start-scan {deviceName}", "Starts a monitor mode scan on the specified device.")
        .AddRow("device stop-scan", "Stops an active scan.")
        .AddRow("quit", "Quits NightDriver");
        AnsiConsole.Write(table);
    }

    private string[] Prompt()
    {
        if (Console.IsInputRedirected)
        {
            Console.Write(">: ");
            return Console.ReadLine()!.Split(' ');
        }
        return AnsiConsole.Prompt(new TextPrompt<string>(">: ")).Split(' ');
    }

    private async Task HandleDeviceList()
    {
        var response = await mediator.RequestAsync<GetWirelessDevicesQuery, NightDriveListResponse<WirelessDeviceModel>>(new GetWirelessDevicesQuery());
        if (!response.IsValid)
        {
            AnsiConsole.MarkupLine("[red]An error occured while executing command.[/]");
            response.Errors.ToList().ForEach(x =>
            {
                AnsiConsole.MarkupLine($"[red]\t- {x.Key} : {x.Value}[/]");
            });
            return;
        }

        AnsiConsole.Write(WirelessDeviceTableFormatter.Format(response.Value!));
    }
    private async Task HandleStartScan()
    {
        var listResponse = await mediator.RequestAsync<GetWirelessDevicesQuery, NightDriveListResponse<WirelessDeviceModel>>(new GetWirelessDevicesQuery());
        if (!listResponse.IsValid)
        {
            AnsiConsole.MarkupLine("[red]An error occured while executing command.[/]");
            listResponse.Errors.ToList().ForEach(x =>
            {
                AnsiConsole.MarkupLine($"[red]\t- {x.Key} : {x.Value}[/]");
            });
            return;
        }

        var selectionPrompt = new SelectionPrompt<string>()
            .AddChoices(listResponse.Value!.Select(x => x.Name));

        var deviceName = AnsiConsole.Prompt(selectionPrompt);

        var scanResponse = await mediator.RequestAsync<BeginDeviceCaptureCommand, NightDriveCommandResponse<WirelessDeviceModel>>(new BeginDeviceCaptureCommand()
        {
            DeviceName = deviceName
        });

        if (!scanResponse.IsValid)
        {
            AnsiConsole.MarkupLine("[red]An error occured while executing command.[/]");
            scanResponse.Errors.ToList().ForEach(x =>
            {
                AnsiConsole.MarkupLine($"[red]\t- {x.Key} : {x.Value}[/]");
            });
            return;
        }

        AnsiConsole.MarkupLine($"Beginning scan for device [yellow]{deviceName}[/]");
    }
    private async Task HandleStopScan()
    {
        var response = await mediator.RequestAsync<StopDeviceCaptureCommand, NightDriveCommandResponse<bool>>(new StopDeviceCaptureCommand());
        if (!response.IsValid)
        {
            AnsiConsole.MarkupLine("[red]An error occured while executing command.[/]");
            response.Errors.ToList().ForEach(x =>
            {
                AnsiConsole.MarkupLine($"[red]\t- {x.Key} : {x.Value}[/]");
            });
            return;
        }
    }
}