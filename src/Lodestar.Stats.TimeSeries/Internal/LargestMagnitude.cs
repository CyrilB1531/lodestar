#if NET
using System.Numerics;
using System.Runtime.InteropServices;
#endif

namespace Lodestar.Stats.TimeSeries.Internal;

/// <summary>The largest <c>|value|</c> of a finite block, a block of lanes at a time on net10.</summary>
/// <remarks>
/// The time series' unit scale reads it (#1779). A comparison, not <c>Math.Max</c>, whose NaN and signed-zero rules
/// cost the scan more than its reads; a NaN may drop or keep its lane's other values on net10, as the hardware's maximum
/// has it, so its callers, <see cref="SeriesChecks.UnitScale"/> and <see cref="SeriesChecks.UnitExponentsOf"/>, read only
/// series every public entry point has refused non-finite values from.
/// </remarks>
internal static class LargestMagnitude
{
    /// <summary>The largest <c>|value|</c>, zero for an empty block.</summary>
    internal static double Of(ReadOnlySpan<double> values)
    {
        double largest = 0.0;
        int start = 0;
#if NET
        if (Vector.IsHardwareAccelerated)
        {
            ReadOnlySpan<Vector<double>> blocks = MemoryMarshal.Cast<double, Vector<double>>(values);
            Vector<double> lanes = LaneMaxima(blocks);
            for (int lane = 0; lane < Vector<double>.Count; lane++)
            {
                largest = lanes[lane] > largest ? lanes[lane] : largest;
            }

            start = blocks.Length * Vector<double>.Count;
        }
#endif
        for (int row = start; row < values.Length; row++)
        {
            double size = Math.Abs(values[row]);
            largest = size > largest ? size : largest;
        }

        return largest;
    }

    /// <summary>The largest <c>|value|</c> of each variable of a row-major block, zero for one with no value.</summary>
    /// <remarks>
    /// Where the variables divide a vector, lane <c>l</c> holds variable <c>l mod K</c> throughout and <see cref="Of"/>'s
    /// four accumulators serve; otherwise one accumulator per vector of a chunk of <c>K</c> vectors. A strided scalar
    /// scan cost the VAR 7% at 5,000 × 2 (#1791).
    /// </remarks>
    internal static double[] PerVariable(ReadOnlySpan<double> values, int variableCount)
    {
        var largest = new double[variableCount];
        int start = 0;
#if NET
        if (Vector.IsHardwareAccelerated && values.Length >= variableCount * Vector<double>.Count)
        {
            start = Vector<double>.Count % variableCount == 0
                ? LaneMapped(values, largest)
                : Chunked(values, largest);
        }
#endif
        for (int row = start; row < values.Length; row++)
        {
            int variable = row % variableCount;
            double size = Math.Abs(values[row]);
            largest[variable] = size > largest[variable] ? size : largest[variable];
        }

        return largest;
    }
#if NET

    /// <summary>The vector blocks of <paramref name="values"/> folded into <paramref name="largest"/>; returns where they end.</summary>
    private static int LaneMapped(ReadOnlySpan<double> values, double[] largest)
    {
        ReadOnlySpan<Vector<double>> blocks = MemoryMarshal.Cast<double, Vector<double>>(values);
        Fold(LaneMaxima(blocks), 0, largest);
        return blocks.Length * Vector<double>.Count;
    }

    /// <summary>The largest <c>|value|</c> each lane of the blocks holds.</summary>
    /// <remarks>
    /// Four accumulators and MaxNative, whose NaN and signed-zero rules are the hardware's: a third of one accumulator's
    /// Vector.Max, 3,380 ns over 4,000 values (Review A pass 15).
    /// </remarks>
    private static Vector<double> LaneMaxima(ReadOnlySpan<Vector<double>> blocks)
    {
        Vector<double> a = Vector<double>.Zero, b = a, c = a, d = a;
        int block = 0;
        for (; block + 3 < blocks.Length; block += 4)
        {
            a = Vector.MaxNative(a, Vector.Abs(blocks[block]));
            b = Vector.MaxNative(b, Vector.Abs(blocks[block + 1]));
            c = Vector.MaxNative(c, Vector.Abs(blocks[block + 2]));
            d = Vector.MaxNative(d, Vector.Abs(blocks[block + 3]));
        }

        for (; block < blocks.Length; block++)
        {
            a = Vector.MaxNative(a, Vector.Abs(blocks[block]));
        }

        return Vector.MaxNative(Vector.MaxNative(a, b), Vector.MaxNative(c, d));
    }

    /// <summary>The whole chunks of <c>K</c> vector blocks folded into <paramref name="largest"/>; returns where they end.</summary>
    private static int Chunked(ReadOnlySpan<double> values, double[] largest)
    {
        int variableCount = largest.Length;
        ReadOnlySpan<Vector<double>> blocks = MemoryMarshal.Cast<double, Vector<double>>(values);
        var accumulators = new Vector<double>[variableCount];
        int chunks = blocks.Length / variableCount;
        for (int chunk = 0; chunk < chunks; chunk++)
        {
            int at = chunk * variableCount;
            for (int position = 0; position < variableCount; position++)
            {
                accumulators[position] = Vector.MaxNative(accumulators[position], Vector.Abs(blocks[at + position]));
            }
        }

        for (int position = 0; position < variableCount; position++)
        {
            Fold(accumulators[position], position * Vector<double>.Count, largest);
        }

        return chunks * variableCount * Vector<double>.Count;
    }

    /// <summary>Folds a vector whose first lane is value <paramref name="offset"/> of the block into each variable's largest.</summary>
    private static void Fold(Vector<double> lanes, int offset, double[] largest)
    {
        for (int lane = 0; lane < Vector<double>.Count; lane++)
        {
            int variable = (offset + lane) % largest.Length;
            largest[variable] = lanes[lane] > largest[variable] ? lanes[lane] : largest[variable];
        }
    }
#endif
}
