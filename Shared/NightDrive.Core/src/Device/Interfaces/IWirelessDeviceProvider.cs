using SharpPcap;

namespace NightDrive.Core.Device.Interfaces;

public interface IWirelessDeviceProvider
{
    event PacketArrivalEventHandler OnPacketArrival;
    ILiveDevice GetDevice(string? name = null, string? macAddress = null);
    IEnumerable<ILiveDevice> GetDevices();
    ILiveDevice? GetActiveDevice();

    void BeginCapture(ILiveDevice device);
    void EndCapture();
}