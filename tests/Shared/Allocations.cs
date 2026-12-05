using Xunit;

namespace Lodestar.Tests.Fixtures;

/// <summary>What a warmed operation allocates on the thread that runs it, the least of three runs (#1895).</summary>
/// <remarks>
/// One run is not a measurement: a full parallel suite once charged an asynchronous save 5,384,984 bytes against
/// its 3,300,000 bound, and three reruns alone passed. A regression shows on every run, a disturbance on one — its
/// cause unproven: a collection, a pool trimmed and a method tiered up are the candidates — so the least of three
/// keeps the first and drops the second. A run resumed on another thread measured nothing and is not counted.
/// </remarks>
internal static class Allocations
{
    private const int Runs = 3;

    /// <summary>The least <paramref name="run"/> returns over three calls, each a whole run, set-up included.</summary>
    public static long Least(Func<long> run)
    {
        long least = long.MaxValue;
        for (int attempt = 0; attempt < Runs; attempt++)
        {
            least = Math.Min(least, run());
        }

        return least;
    }

    /// <summary><see cref="Least(Func{long})"/> for a run that awaits.</summary>
    public static async Task<long> LeastAsync(Func<Task<long>> run)
    {
        long least = long.MaxValue;
        for (int attempt = 0; attempt < Runs; attempt++)
        {
            least = Math.Min(least, await run());
        }

        // Else every run resumed elsewhere, and a difference of two such results would pass having measured nothing.
        Assert.True(least != long.MaxValue, "Every run resumed on another thread, so none was measured.");
        return least;
    }

    /// <summary>The bytes <paramref name="measured"/> allocates on this thread.</summary>
    public static long Of(Action measured)
    {
        long before = GC.GetAllocatedBytesForCurrentThread();
        measured();
        return GC.GetAllocatedBytesForCurrentThread() - before;
    }

    /// <summary>The bytes <paramref name="measured"/> allocates, or <see cref="long.MaxValue"/> if it resumed elsewhere.</summary>
    public static async Task<long> OfAsync(Func<Task> measured)
    {
        int thread = Environment.CurrentManagedThreadId;
        long before = GC.GetAllocatedBytesForCurrentThread();
        await measured();
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        return Environment.CurrentManagedThreadId == thread ? allocated : long.MaxValue;
    }
}
