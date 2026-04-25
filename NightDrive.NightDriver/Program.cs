using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NightDrive.Core;
using NightDrive.NightDriver;
using NightDrive.NightDriver.Services;

var builder = new HostBuilder();

builder.ConfigureServices(x =>
{
    x.AddTransient<ConsoleDriver>();
    x.AddCore();
    x.AddHttpClient<NightDriveHQHttpClient>();
    x.AddHostedService<ConsoleDriver>();
    x.AddHostedService<PacketExportService>();
});

var app = builder.Build();


await app.RunAsync();
