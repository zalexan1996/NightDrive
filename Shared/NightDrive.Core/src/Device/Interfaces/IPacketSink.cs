using NightDrive.Core.Device.Models;
using SharpPcap;

namespace NightDrive.Core.Device.Interfaces;

public interface IPacketSink
{
    void Append(string runId, PacketCapture packetCapture);
    void ResetCounter();
    ICollection<PacketModel> Pop();
    void Push(ICollection<PacketModel> packets);
}