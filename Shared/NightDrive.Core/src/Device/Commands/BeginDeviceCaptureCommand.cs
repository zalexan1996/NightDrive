using Mediator.Net.Context;
using Mediator.Net.Contracts;
using NightDrive.Common.Models;
using NightDrive.Core.Device.Interfaces;
using NightDrive.Core.Device.Models;

namespace NightDrive.Core.Device.Commands;

public class BeginDeviceCaptureCommand : IRequest
{
    public string? DeviceName { get; set; }
    public string? MacAddress { get; set; }
}

internal class BeginDeviceCaptureCommandHandler(IWirelessDeviceProvider deviceProvider)
    : IRequestHandler<BeginDeviceCaptureCommand, NightDriveCommandResponse<WirelessDeviceModel>>
{
    public Task<NightDriveCommandResponse<WirelessDeviceModel>> Handle(IReceiveContext<BeginDeviceCaptureCommand> context, CancellationToken cancellationToken)
    {
        var device = deviceProvider.GetDevice(name: context.Message.DeviceName, macAddress: context.Message.MacAddress);

        deviceProvider.BeginCapture(device);
        
        var result = NightDriveCommandResponse.Success(WirelessDeviceModel.FromNpcap(device));

        return Task.FromResult(result);
    }
}