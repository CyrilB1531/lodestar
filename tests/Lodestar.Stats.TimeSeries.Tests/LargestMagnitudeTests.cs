using Lodestar.Stats.TimeSeries.Internal;
using Xunit;

namespace Lodestar.Stats.TimeSeries.Tests;

/// <summary>The per-variable scan against a plain strided maximum, over every lane layout its two vector paths take.</summary>
public sealed class LargestMagnitudeTests
{
    [Fact]
    public void Each_variable_reads_its_own_largest_magnitude_at_every_count_and_length()
    {
        // CA5394: a seeded Random draws reproducible test data; no security use.
#pragma warning disable CA5394
        var random = new Random(17);
        for (int variables = 1; variables <= 9; variables++)
        {
            for (int rows = 0; rows <= 40; rows++)
            {
                double[] values = [.. Enumerable.Range(0, rows * variables)
                    .Select(_ => (random.NextDouble() - 0.5) * Math.Pow(2.0, random.Next(-40, 40)))];
                var expected = new double[variables];
                for (int at = 0; at < values.Length; at++)
                {
                    expected[at % variables] = Math.Max(expected[at % variables], Math.Abs(values[at]));
                }

                Assert.Equal(expected, LargestMagnitude.PerVariable(values, variables));
            }
        }
#pragma warning restore CA5394
    }
}
