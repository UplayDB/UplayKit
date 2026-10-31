using Uplay.Demux;

namespace UplayKit;

public class DemuxEventArgs(DataMessage data) : EventArgs
{
    public DataMessage Data { get; set; } = data;
}