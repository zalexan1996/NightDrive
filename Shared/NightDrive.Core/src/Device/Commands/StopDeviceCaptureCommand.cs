using Mediator.Net.Context;
using Mediator.Net.Contracts;
using NightDrive.Common.Models;
using NightDrive.Core.Device.Interfaces;

namespace NightDrive.Core.Device.Commands;

public class StopDeviceCaptureCommand : IRequest { }

internal class StopDeviceCaptureCommandHandler(IWirelessDeviceProvider deviceProvider)
    : IRequestHandler<StopDeviceCaptureCommand, NightDriveCommandResponse<bool>>
{
    public Task<NightDriveCommandResponse<bool>> Handle(IReceiveContext<StopDeviceCaptureCommand> context, CancellationToken cancellationToken)
    {
        deviceProvider.EndCapture();
        
        var result = NightDriveCommandResponse.Success(true);

        return Task.FromResult(result);
    }
}