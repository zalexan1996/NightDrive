using PacketDotNet;
using SharpPcap;

namespace NightDrive.Core.Device.Models;

public record PacketModel
{
    public string RunId { get; set; }
    public ulong PacketId { get; set; }
    public Memory<byte> Bytes { get; set; }
    public DateTime Timestamp { get; set; } 

    public PacketModel()
    {
        
    }
    public PacketModel(PacketCapture packetCapture, string runId, ulong packetId)
    {
        RunId = runId;
        PacketId = packetId;

        Bytes = new Memory<byte>(packetCapture.Data.ToArray());
        Timestamp = packetCapture.Header.Timeval.Date;
    }

    public override string ToString()
    {
        return $"{RunId}_{PacketId}";
    }
}