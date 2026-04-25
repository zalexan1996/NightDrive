using Microsoft.Extensions.Caching.Memory;
using NightDrive.Core.Device.Interfaces;
using NightDrive.Core.Device.Models;
using SharpPcap;

namespace NightDrive.Core.Device.Services;

public class PacketSink(IMemoryCache cache) : IPacketSink
{
    ulong counter = 1;
    private readonly List<string> _cacheKeys = new();

    public void Append(string runId, PacketCapture packetCapture)
    {
        var record = new PacketModel(packetCapture, runId, counter);
        var key = record.ToString();

        cache.Set(key, record);
        _cacheKeys.Add(key);
        
        counter++;
    }

    public void ResetCounter()
    {
        counter = 0;
    }

    public ICollection<PacketModel> Pop()
    {
        var result = new List<PacketModel>();
        
        foreach (var key in _cacheKeys)
        {
            if (cache.TryGetValue(key, out PacketModel? packet))
            {
                result.Add(packet);
                cache.Remove(key);
            }
        }
        
        _cacheKeys.Clear();
        return result;
    }

    public void Push(ICollection<PacketModel> packets)
    {
        foreach (var packet in packets)
        {
            var key = packet.ToString();
            cache.Set(key, packet);
            _cacheKeys.Add(key);
        }
    }
}