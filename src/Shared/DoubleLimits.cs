namespace Lodestar.Internal;

/// <summary>The edges of the doubles the numeric code tests against, written once.</summary>
internal static class DoubleLimits
{
    /// <summary>The smallest positive normal double, <c>2^-1022</c>; below it a value keeps fewer than 53 bits.</summary>
    internal const double SmallestNormal = 2.2250738585072014e-308;
}
