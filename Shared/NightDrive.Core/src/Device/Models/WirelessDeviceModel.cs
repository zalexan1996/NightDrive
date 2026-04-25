using System.Net.NetworkInformation;
using PacketDotNet;
using SharpPcap;

namespace NightDrive.Core.Device.Models;

public class WirelessDeviceModel
{
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string Filter { get; set; }
    public required string LastError { get; set; }
    public required LinkLayers LinkType { get; set; }
    public required PhysicalAddress? MacAddress { get; set; }
    public bool IsStarted { get; set; }
    public uint ReceivedPackets { get; set; }
    public uint DroppedPackets { get; set; }
    public uint InterfaceDroppedPackets { get; set; }
    public TimeSpan StopCaptureTimeout { get; set; }
    public TimestampResolution TimestampResolution { get; set; }

    internal static WirelessDeviceModel FromNpcap(ILiveDevice liveDevice)
    {
        var model = new WirelessDeviceModel()
        {
            Name = liveDevice.Name,
            Description = liveDevice.Description,
            Filter = liveDevice.Filter == null ? "N/A" : liveDevice.Filter,
            LastError = liveDevice.LastError == null ? "N/A" : liveDevice.LastError,
            LinkType = liveDevice.LinkType,
            MacAddress = liveDevice.MacAddress,
            IsStarted = liveDevice.Started,
            ReceivedPackets = liveDevice.Statistics?.ReceivedPackets ?? 0,
            DroppedPackets = liveDevice.Statistics?.DroppedPackets ?? 0,
            InterfaceDroppedPackets = liveDevice.Statistics?.InterfaceDroppedPackets ?? 0,
            StopCaptureTimeout = liveDevice.StopCaptureTimeout,
            TimestampResolution = liveDevice.TimestampResolution
        };

        return model;
    }
}