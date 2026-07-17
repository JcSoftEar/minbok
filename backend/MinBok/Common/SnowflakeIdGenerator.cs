namespace MinBok.Common;

public class SnowflakeIdGenerator
{
    private readonly long _workerId;
    private long _lastTimestamp = -1L;
    private long _sequence = 0L;
    private readonly object _lock = new();

    private const long WorkerIdBits = 10L;
    private const long SequenceBits = 12L;
    private const long MaxWorkerId = -1L ^ (-1L << (int)WorkerIdBits);
    private const long WorkerIdShift = SequenceBits;
    private const long TimestampShift = SequenceBits + WorkerIdBits;
    private const long Epoch = 1735689600000L; // 2025-01-01 00:00:00 UTC

    public SnowflakeIdGenerator(long workerId)
    {
        if (workerId < 0 || workerId > MaxWorkerId)
            throw new ArgumentException($"WorkerId must be between 0 and {MaxWorkerId}");
        _workerId = workerId;
    }

    public long NextId()
    {
        lock (_lock)
        {
            var timestamp = GetCurrentTimestamp();

            if (timestamp < _lastTimestamp)
                throw new InvalidOperationException("Clock moved backwards");

            if (timestamp == _lastTimestamp)
            {
                _sequence = (_sequence + 1) & ((1 << (int)SequenceBits) - 1);
                if (_sequence == 0)
                {
                    while (timestamp <= _lastTimestamp)
                        timestamp = GetCurrentTimestamp();
                }
            }
            else
            {
                _sequence = 0L;
            }

            _lastTimestamp = timestamp;

            return ((timestamp - Epoch) << (int)TimestampShift)
                   | (_workerId << (int)WorkerIdShift)
                   | _sequence;
        }
    }

    private static long GetCurrentTimestamp() =>
        DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
}
