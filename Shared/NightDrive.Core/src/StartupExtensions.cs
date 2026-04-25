using System.Security.Cryptography.X509Certificates;
using Mediator.Net;
using Mediator.Net.MicrosoftDependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using NightDrive.Core.Device.Interfaces;
using NightDrive.Core.Device.Services;

namespace NightDrive.Core;

public static class StartupExtensions
{
    public static void AddCore(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddSingleton<IWirelessDeviceProvider, WirelessDeviceProvider>();
        services.AddSingleton<IPacketSink, PacketSink>();
        services.RegisterMediator(new MediatorBuilder().RegisterHandlers(typeof(MediatorAssemblyPointer).Assembly));
    }
}

internal sealed class MediatorAssemblyPointer { }