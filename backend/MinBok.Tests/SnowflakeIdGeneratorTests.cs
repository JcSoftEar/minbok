using System.Collections.Concurrent;
using MinBok.Common;

namespace MinBok.Tests;

public class SnowflakeIdGeneratorTests
{
    [Fact]
    public void NextId_Returns_StrictlyIncreasingIds()
    {
        var generator = new SnowflakeIdGenerator(workerId: 1);
        var previous = 0L;

        for (var i = 0; i < 10_000; i++)
        {
            var id = generator.NextId();
            Assert.True(id > previous, $"ID {id} should be greater than {previous}");
            previous = id;
        }
    }

    [Fact]
    public void NextId_NoDuplicateIds_InSingleThread()
    {
        var generator = new SnowflakeIdGenerator(workerId: 1);
        var ids = new HashSet<long>();

        for (var i = 0; i < 10_000; i++)
        {
            var id = generator.NextId();
            Assert.True(ids.Add(id), $"Duplicate ID detected: {id}");
        }
    }

    [Fact]
    public void NextId_NoDuplicateIds_UnderConcurrentLoad()
    {
        var generator = new SnowflakeIdGenerator(workerId: 1);
        var ids = new ConcurrentBag<long>();

        Parallel.For(0, 10, _ =>
        {
            for (var i = 0; i < 2_000; i++)
                ids.Add(generator.NextId());
        });

        Assert.Equal(20_000, ids.Distinct().Count());
    }

    [Fact]
    public void NextId_IdsAreCorrectlyOrdered_UnderConcurrentLoad()
    {
        var generator = new SnowflakeIdGenerator(workerId: 1);
        var ids = new ConcurrentBag<long>();

        Parallel.For(0, 10, _ =>
        {
            for (var i = 0; i < 2_000; i++)
                ids.Add(generator.NextId());
        });

        var sorted = ids.OrderBy(x => x).ToList();
        for (var i = 1; i < sorted.Count; i++)
            Assert.True(sorted[i] > sorted[i - 1], $"IDs out of order at index {i}");
    }

    [Fact]
    public void Constructor_Throws_ForNegativeWorkerId()
    {
        Assert.Throws<ArgumentException>(() => new SnowflakeIdGenerator(-1));
    }

    [Fact]
    public void Constructor_Throws_ForWorkerIdExceedsMax()
    {
        var maxWorkerId = (1L << 10) - 1; // 1023
        Assert.Throws<ArgumentException>(() => new SnowflakeIdGenerator(maxWorkerId + 1));
    }

    [Fact]
    public void Constructor_Accepts_ValidWorkerId()
    {
        var maxWorkerId = (1L << 10) - 1; // 1023
        var ex = Record.Exception(() => new SnowflakeIdGenerator(0));
        Assert.Null(ex);

        ex = Record.Exception(() => new SnowflakeIdGenerator(maxWorkerId));
        Assert.Null(ex);
    }

    [Fact]
    public void DifferentWorkerIds_ProduceDifferentIdRanges()
    {
        var gen1 = new SnowflakeIdGenerator(workerId: 0);
        var gen2 = new SnowflakeIdGenerator(workerId: 1);

        var id1 = gen1.NextId();
        var id2 = gen2.NextId();

        // IDs from different workers should not be equal
        Assert.NotEqual(id1, id2);
    }

    [Fact]
    public void Id_ContainsExpected_WorkerIdBits()
    {
        // Worker ID is stored in bits 12-21 (10 bits starting at bit 12)
        var generator = new SnowflakeIdGenerator(workerId: 42);
        var id = generator.NextId();

        var extractedWorkerId = (id >> 12) & ((1L << 10) - 1);
        Assert.Equal(42L, extractedWorkerId);
    }
}
