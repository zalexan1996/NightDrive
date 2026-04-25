using Microsoft.Extensions.Caching.Memory;
using NightDrive.Core.Device.Interfaces;
using SharpPcap;

namespace NightDrive.Core.Device.Services;

internal class WirelessDeviceProvider(IPacketSink packetSink) : IWirelessDeviceProvider, IDisposable
{
    public event PacketArrivalEventHandler? OnPacketArrival;

    internal ILiveDevice? _activeDevice = null;
    internal string? _runId = null;
    private Task? _captureTask;

    public ILiveDevice GetDevice(string? name = null, string? macAddress = null)
    {
        var all =  GetDevices();

        return all
            .Where(x => name == null || x.Name.Contains(name))
            .Where(x => (macAddress == null) || (x.MacAddress != null && x.MacAddress.ToString().ToLower() == macAddress.ToLower()))
            .Single();
    }

    public IEnumerable<ILiveDevice> GetDevices()
    {
        var devices = CaptureDeviceList.Instance;

        foreach (var device in devices)
        {
            yield return device;
        }
    }


    public void BeginCapture(ILiveDevice device)
    {
        if (_activeDevice is not null)
        {
            throw new InvalidOperationException("There is already an active device capturing packets.");
        }

        if (device.Started)
        {
            throw new InvalidOperationException("The requested device is already capturing packets.");
        }

        _activeDevice = device;
        _runId = Guid.NewGuid().ToString()
            .Replace("-",string.Empty)
            .Replace("{",string.Empty)
            .Replace("}",string.Empty);
        try
        {
            // Try to open with monitor mode
            device.Open(new DeviceConfiguration()
            {
                Monitor = MonitorMode.Active
            });
        }
        catch (PcapException)
        {
            throw new InvalidOperationException("The requested device does not support monitor mode.");
        }

        packetSink.ResetCounter();
        device.OnPacketArrival += HandlePacketArrival;
        
        // Run capture on a background thread
        _captureTask = Task.Run(() => device.Capture());
    }

    private void HandlePacketArrival(object sender, PacketCapture packet)
    {
        if (_runId is not null)
        {
            var data = BitConverter.ToString(packet.Data.ToArray());
            packetSink.Append(_runId, packet);
            OnPacketArrival?.Invoke(sender, packet);
        }
    }

    public void EndCapture()
    {
        if (_activeDevice is null)
        {
            throw new ArgumentNullException("There is no active device.");
        }

        _activeDevice.OnPacketArrival -= HandlePacketArrival;
        _activeDevice.StopCapture();
        _activeDevice.Close();
        _runId = null;
        
        // Wait for the capture task to complete
        _captureTask?.Wait(TimeSpan.FromSeconds(5));
        
        _activeDevice = null;
    }

    public ILiveDevice? GetActiveDevice()
    {
        return _activeDevice;
    }

    public void Dispose()
    {
        if (_activeDevice is not null)
        {
            EndCapture();
        }
    }
}