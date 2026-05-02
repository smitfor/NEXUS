using System.Threading;

namespace NEXUS;

public class RoomIdGenerator
{
    private static int _counterRoom = 100;

    public string Generator()
    {
        Interlocked.Increment(ref _counterRoom);
        return $"ROOM_{_counterRoom}";
    }
}