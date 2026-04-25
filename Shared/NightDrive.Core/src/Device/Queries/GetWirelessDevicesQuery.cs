using NightDrive.Core.Device.Interfaces;
using NightDrive.Core.Device.Models;
using Mediator.Net.Contracts;
using Mediator.Net.Context;
using NightDrive.Common.Models;
using SharpPcap;

namespace NightDrive.Core.Device.Queries;

public class GetWirelessDevicesQuery : IRequest { }

internal class GetWirelessDevicesQueryHandler(IWirelessDeviceProvider deviceProvider) 
    : IRequestHandler<GetWirelessDevicesQuery, NightDriveListResponse<WirelessDeviceModel>>
{
    public Task<NightDriveListResponse<WirelessDeviceModel>> Handle(IReceiveContext<GetWirelessDevicesQuery> context, CancellationToken cancellationToken)
    {
        var devices = deviceProvider.GetDevices();

        var deviceModels = devices.Where(x => x.Description.Contains("Wireless") || x.Description.Contains("Wi-Fi"))
            .Select(x =>
        {
            x.Open(DeviceModes.Promiscuous, 1000);
            
            var model = WirelessDeviceModel.FromNpcap(x);
            
            x.Close();
            return model;
        });

        return Task.FromResult(NightDriveListResponse.Success(deviceModels.ToList()));
    }
}