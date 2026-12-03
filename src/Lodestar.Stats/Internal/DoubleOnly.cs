namespace Lodestar.Stats.Internal;

/// <summary>The F and Student tails and quantiles in doubles alone, which <c>acceptPrecisionLoss</c> selects (#1752).</summary>
/// <remarks>
/// The incomplete beta is the continued fraction of Abramowitz and Stegun 26.5.8, its even part evaluated by Steed's method
/// over one denominator a pair, so each pair costs one division, where its estimated error allows; the front is
/// <see cref="Beta.FastFront"/>, and a shape of one is the closed form. Temme's expansion takes both shapes from 3e4 within
/// a factor of 1000, or from 1e4 where neither the fraction nor BGRAT holds, and the double forms of <see cref="Beta.RegularizedIncomplete(double, double, double, double, in Beta.ShapeLogs, double)"/>
/// DiDonato and Morris's region, one shape from 1000 and the other's cube under its square, or a shape past 1e15. Each member
/// answers NaN outside the region it holds, where the caller takes the exact path. The quantiles are Halley's iteration.
/// </remarks>
internal static class DoubleOnly
{
    // Below it the shapes are the exact path's: dfs under one, where the small-shape forms take over.
    private const double MinimumShape = 0.5;

    // A cap far inside the range of the pair's denominators, of order the seventh power of the shape, which overflow near a
    // shape of 1e44. Past it the double forms take the shapes.
    private const double MaximumFractionShape = 1e15;

    // DiDonato and Morris's expansion holds from this large shape, its small one's cube under its square.
    private const double ExpansionLargeShape = 1000.0;

    // Temme's expansion takes both shapes from UniformShape only within this ratio: past it, at dfs (3.9e144, 172188), its
    // tail read 3e-11 from the exact path's, where BGRAT holds 1e-13 (spec 1752).
    private const double LopsidedRatio = 1e3;

    // The fraction's error FractionError may estimate, and its two coefficients, fitted over above the measured worst.
    private const double FractionTolerance = 5e-11;
    private const double FractionLoss = 4e-15;
    private const double FractionDrift = 3e-17;
    private const double FirstTermLoss = 4e-16;

    // Standard deviations, or a small point, past which FarAnswer bounds the small tail before any method runs: near the
    // normal law a tail falls under the floor from z = 36, and a heavy one shows as a point near an end.
    private const double FarDeviation = 30.0;
    private const double FarPoint = 1e-20;

    // FarAnswer's thresholds in logs: half the smallest subnormal, under which a tail rounds to 0; half an ulp below one,
    // under which one less a tail rounds to 1; SmallestHeld. log √(2π), and the logs' rounding margin.
    private const double LogHalfSmallest = -745.1332191019412;
    private const double LogHalfUlpOfOne = -37.43;
    private const double LogSmallestHeld = -644.72;
    private const double LogRootTwoPi = 0.9189385332046728;
    private const double FarMargin = 1e-15;

    // From here in both shapes Temme's expansion, UniformBeta, takes the tail: nearer the mean of shapes (99999, 99999) the
    // fraction took 13.6 us to the exact path's 4.9, and the expansion held 1.93e-11 of 60-digit sums at worst (spec 1752).
    private const double UniformShape = 3e4;

    // From here Temme's expansion takes a tail the fraction would lose where BGRAT fails: the fraction's first term cancels by
    // (a + b)ε near its switch point, and the median quantiles of dfs (48713, 347225) fell to the exact path (#1752's sweep).
    private const double TemmeFallbackShape = 1e4;

    // A guard, not the stopping rule: past it the exact path answers.
    private const int MaxPairs = 4000;

    // Below it a front or a target is the exact path's, whose subnormal forms this path does not carry.
    private const double SmallestHeld = 1e-280;

    // The benchmarks' quantiles settle in two or three tails, the last confirming; past this many the exact path answers.
    private const int MaxSteps = 16;

    // A step this small, 2^-50 relative to the small side, four to eight of its ulps, has settled the root.
    private const double SettledStep = 8.881784197001252e-16;

    // Halley's predicted error, four times over, under 2^-53 of the small side, an ulp at most, settles the root.
    private const double PredictedError = 1.1102230246251565e-16;
    private const double PredictionMargin = 4.0;

    // The residual a settled root's tail may keep, relative to the target: the tails' promised reach, 1e-10 of the exact path
    // over the sweep of DoubleOnlySweepTests (spec 1752), so a root the iteration settles is one the noise allows.
    private const double ResidualTolerance = 1e-10;

    // Ulps of the small side whose move of the tail a settled root's residual may keep: the double nearest a root leaves half
    // of one, and Halley's settling may land a neighbour off it, so two.
    private const double UlpReach = 2.0;

    /// <summary>The F tail, upper where <paramref name="upper"/>, at a positive finite <paramref name="f"/>; NaN outside the region.</summary>
    internal static double FisherTail(double f, double dfn, double dfd, bool upper)
    {
        double a = dfn / 2.0;
        double b = dfd / 2.0;
        if (!(f > 0.0 && f < double.PositiveInfinity) || !HoldsShapes(a, b))
        {
            return double.NaN;
        }
        (double x, double y) = Split(f, dfn, dfd);
        if (!(x >= SmallestHeld && y >= SmallestHeld))
        {
            return double.NaN;
        }
        // From UniformShape, where Temme's expansion reads it, the distance from the mean from f, as Beta.FisherDeviation forms
        // it from 1e5: from the rounded x, the band's worst far tail stood 2.16e-11 from 60-digit sums, 1.93e-11 so (spec 1752).
        double deviation = a >= UniformShape && b >= UniformShape ? (f - 1.0) * (x / f) / (1.0 + (dfn / dfd)) : double.NaN;
        return Tail(a, b, x, y, upper, deviation);
    }

    /// <summary>Student's upper tail at a finite <paramref name="t"/>; NaN outside the region.</summary>
    internal static double StudentSf(double t, double df)
    {
        double a = df / 2.0;
        // Past 1e50 the exact path reads the far tail's leading term, x under 1e-100 df, and past NormalLimitDf the normal law.
        if (!(Math.Abs(t) <= 1e50) || !HoldsShapes(a, 0.5) || df >= Beta.NormalLimitDf)
        {
            return double.NaN;
        }
        double square = t * t;
        double sum = df + square;
        double x = df / sum;
        double y = square / sum;
        if (!(x >= SmallestHeld && y >= SmallestHeld))
        {
            // At t = 0 the tail is one half, and a t whose square is under the doubles' grain leaves it there.
            return y >= SmallestHeld ? double.NaN : 0.5;
        }
        // The floor on the tail returned, one-sided, as F's: on the doubled beta, one-sided tails from 5e-281 stayed here.
        double whole = TailWithFront(a, 0.5, x, y, upper: false, (double.NaN, double.NaN, true), out double front);
        double half = 0.5 * whole;
        return Floored(t >= 0.0 ? half : 1.0 - half, front);
    }

    /// <summary>The F quantile, of the lower tail where <paramref name="givenLower"/>, else of the upper, at a p inside
    /// (0, 1); NaN outside the region or where the iteration does not settle.</summary>
    internal static double FisherQuantile(double p, bool givenLower, double dfn, double dfd)
    {
        double a = dfn / 2.0;
        double b = dfd / 2.0;
        if (!(p > 0.0 && p < 1.0) || !HoldsShapes(a, b))
        {
            return double.NaN;
        }
        (double lower, double upper) = givenLower ? (p, 1.0 - p) : (1.0 - p, p);
        double logBeta = Beta.LogBeta(a, b);
        (double X, double Y) seed = Seed(lower, upper, a, b, logBeta);
        // A seed whose statistic falls outside the region's roots hands the call over before iterating: after, it cost 3 times
        // the exact path (#1752's review).
        if (!InStatistics(dfd * seed.X / (dfn * seed.Y)))
        {
            return double.NaN;
        }
        (double x, double y) = Invert(lower, upper, a, b, seed, logBeta);
        double f = dfd * x / (dfn * y);
        return InStatistics(f) ? f : double.NaN;
    }

    /// <summary>Student's quantile, of the upper tail where <paramref name="upper"/>, else of the lower, at a p inside
    /// (0, 1); NaN outside the region or where the iteration does not settle.</summary>
    internal static double StudentQuantile(double p, bool upper, double df)
    {
        double a = df / 2.0;
        if (!(p > 0.0 && p < 1.0) || !HoldsShapes(a, 0.5) || df >= Beta.NormalLimitDf)
        {
            return double.NaN;
        }
        // The one-sided tail beyond |t|, at most one half, is half of I_x(df/2, ½) at x = df/(df + t²).
        double tail = p > 0.5 ? 1.0 - p : p;
        double whole = 2.0 * tail;
        // A tail under e^(-340 df) puts |t| past about e^340, x past SmallestHeld: handed over before its seed is taken.
        if (-Math.Log(tail) > 340.0 * df)
        {
            return double.NaN;
        }
        double logBeta = Beta.LogBeta(a, 0.5);
        double t0 = new Beta.StudentTail(df, logBeta).Seed(tail);
        (double x, double y) = Invert(whole, 1.0 - whole, a, 0.5, StudentSplit(t0, df), logBeta);
        double t = Math.Sqrt(df * y / x);
        if (!(t < double.PositiveInfinity))
        {
            return double.NaN;
        }
        // Below the median for the lower tail's p under one half and the upper's past it.
        bool below = (p < 0.5) != upper;
        return below ? -t : t;
    }

    /// <summary><c>df/(df + t²)</c> and its complement from <c>r = t/√df</c>, as <c>1/r²</c> where <c>r²</c> would overflow: a
    /// seed past 1.3e154 squared to +∞ and handed every Cauchy quantile below 1e-154 to the exact path.</summary>
    private static (double X, double Y) StudentSplit(double t, double df)
    {
        double r = Math.Abs(t / Math.Sqrt(df));
        if (r > 1e100)
        {
            double x = 1.0 / r / r;
            return (x, 1.0 - x);
        }
        double square = r * r;
        return (1.0 / (1.0 + square), square / (1.0 + square));
    }

    /// <summary>Whether an F root lies in the region this path answers, from SmallestHeld to its reciprocal.</summary>
    private static bool InStatistics(double f) => f >= SmallestHeld && f <= 1.0 / SmallestHeld;

    /// <summary>Whether both shapes lie in the region this path holds.</summary>
    private static bool HoldsShapes(double a, double b) =>
        a >= MinimumShape && b >= MinimumShape && a < double.PositiveInfinity && b < double.PositiveInfinity;

    /// <summary>F's point and its complement, each one division of <c>d₁f + d₂</c>.</summary>
    private static (double X, double Y) Split(double f, double dfn, double dfd)
    {
        double scaled = dfn * f;
        double sum = scaled + dfd;
        return (scaled / sum, dfd / sum);
    }

    /// <summary><c>I_x(a, b)</c>, or one less it where <paramref name="upper"/>, <c>x + y = 1</c> given apart; NaN where it
    /// or the front falls below SmallestHeld. <paramref name="deviation"/> is F's distance from the mean, for Temme's expansion.</summary>
    internal static double Tail(double a, double b, double x, double y, bool upper, double deviation) =>
        Floored(TailWithFront(a, b, x, y, upper, (deviation, double.NaN, true), out double front), front);

    /// <summary><see cref="Tail"/> before SmallestHeld's floor, and the density's front <c>x^a y^b / B(a, b)</c> for a Halley
    /// step, NaN where a double form or a closed form gave the tail. A front under the floor reads its side as zero: the
    /// inversion needs only the residual's sign there, where the public tails hand the call to the exact path.</summary>
    private static double TailWithFront(
        double a, double b, double x, double y, bool upper, (double Deviation, double LogBeta, bool Public) known, out double front)
    {
        (double deviation, double logBeta, bool asked) = known;
        front = double.NaN;
        // S1244: the shapes at which the integral is a power, in closed form, and I_½(a, a) = ½ by symmetry, which the
        // fraction took 1,980 ns to reach at dfs (2e4, 2e4) where the exact path answers it in 486.
#pragma warning disable S1244
        if (a == 1.0 || b == 1.0)
        {
            return PowerTail(a, b, x, y, upper);
        }
        if (a == b && x == 0.5 && y == 0.5)
        {
            return 0.5;
        }
#pragma warning restore S1244
        double sum = a + b;
        double distance = (x - (a / sum)) / Math.Sqrt(a / sum * b / sum / (sum + 1.0));
        double far = asked && IsFar(distance, x, y) ? FarAnswer(a, b, (x, y), upper) : -1.0;
        if (!(far < 0.0))
        {
            // +∞ for a front marks the answer final: a 0 or a 1 rounded from the bound, which Floored passes as it stands.
            front = double.IsNaN(far) ? double.NaN : double.PositiveInfinity;
            return far;
        }
        Route route = Chosen(a, b, (x, y), distance);
        if (route == Route.DoubleForms)
        {
            return DoubleForms(a, b, x, y, upper, deviation);
        }
        if (route == Route.Temme)
        {
            // S2234: as in DoubleForms.
#pragma warning disable S2234
            return upper ? UniformBeta.Regularized(b, a, y, x, -deviation) : UniformBeta.Regularized(a, b, x, y, deviation);
#pragma warning restore S2234
        }
        if (route == Route.Exact)
        {
            return double.NaN;
        }
        return ByFraction(a, b, (x, y), upper, logBeta, out front);
    }

    /// <summary>The tail by the even fraction and its front, the front given back; a front under SmallestHeld reads its side
    /// as zero, NaN where the fraction does not settle.</summary>
    private static double ByFraction(double a, double b, (double X, double Y) point, bool upper, double logBeta, out double front)
    {
        (double x, double y) = point;
        front = Front(a, b, x, y, logBeta);
        bool direct = x <= (a + 1.0) / (a + b + 2.0);
        if (double.IsNaN(front))
        {
            return double.NaN;
        }
        if (front < SmallestHeld)
        {
            return direct == upper ? 1.0 : 0.0;
        }
        // S2234: the reflection I_x(a, b) = 1 − I_y(b, a), its arguments exchanged on purpose.
#pragma warning disable S2234
        double fraction = direct ? EvenFraction(a, b, x, y) : EvenFraction(b, a, y, x);
#pragma warning restore S2234
        // Unsettled after MaxPairs, a guard rather than the stopping rule, the exact path answers.
        if (double.IsNaN(fraction))
        {
            return double.NaN;
        }
        double side = front * fraction;
        return direct == upper ? 1.0 - side : side;
    }

    /// <summary>A public tail: FarAnswer's as it stands, its front +∞; where the fraction's front falls under SmallestHeld, one
    /// on the large side, whose small one is then under 1e-270 and one less it one exactly, and NaN, for the exact path, on
    /// the small; else Held's.</summary>
    private static double Floored(double tail, double front)
    {
        if (double.IsPositiveInfinity(front))
        {
            return tail;
        }
        if (!(front < SmallestHeld))
        {
            return Held(tail);
        }
        // S1244: one less a side under the floor is one exactly, the large side's whole answer.
#pragma warning disable S1244
        return tail == 1.0 ? 1.0 : double.NaN;
#pragma warning restore S1244
    }

    /// <summary>A tail from SmallestHeld up, else NaN: below it the double forms lose the digits the exact path keeps.</summary>
    private static double Held(double tail) => tail >= SmallestHeld ? tail : double.NaN;

    /// <summary>The method a tail takes, from the error each would leave at (a, b, x).</summary>
    private enum Route
    {
        Fraction,
        DoubleForms,
        Temme,
        Exact,
    }

    /// <summary>The fraction where its estimated error is under FractionTolerance; else DiDonato and Morris's expansion
    /// (BGRAT) where its region holds; else the exact path. Temme's expansion first where both shapes reach UniformShape
    /// within LopsidedRatio of each other, and the double forms past MaximumFractionShape.</summary>
    /// <remarks>Fixed thresholds on the shapes alone missed the fraction's loss near the mean of lopsided shapes, 4.4e-11
    /// at dfs (29810, 2.8e7) (#1752's review); the estimate reads the shapes' ratio and the point's distance too.</remarks>
    private static Route Chosen(double a, double b, (double X, double Y) point, double deviation)
    {
        double large = Math.Max(a, b);
        double small = Math.Min(a, b);
        if (large > MaximumFractionShape || (small >= UniformShape && large <= LopsidedRatio * small))
        {
            return Route.DoubleForms;
        }
        if (FractionError(a, b, point, deviation) <= FractionTolerance)
        {
            return Route.Fraction;
        }
        if (InExpansion(a, b, point.X) || InExpansion(b, a, point.Y))
        {
            return Route.DoubleForms;
        }
        return small >= TemmeFallbackShape && large <= LopsidedRatio * small ? Route.Temme : Route.Exact;
    }

    /// <summary>Whether a point is far enough for FarAnswer to read: past FarDeviation, or within FarPoint of an end.</summary>
    private static bool IsFar(double distance, double x, double y) =>
        distance * distance > FarDeviation * FarDeviation || Math.Min(x, y) < FarPoint;

    /// <summary>A far point's answer from a bound on its small tail, before any method runs: 0 on the small side and 1 on
    /// the large where that tail rounds to 0 or one less it to 1, NaN for the exact path on the small side under the floor,
    /// and −1 to go on.</summary>
    /// <remarks>
    /// Stirling's bounds on Γ give <c>log(1/B(a, b)) ≤ (a + b − ½) log(a + b) − (a − ½) log a − (b − ½) log b − ½ log 2π
    /// + 1/(12(a + b))</c>, so a bound on the front, and LogTailOverFront bounds the tail over it, the reflected side
    /// likewise. Computed, these far tails cost the exact path's time on top of their own:
    /// FisherSnedecorCdf(3018.2, 4118.26, 6559.62) took 420 ns to its 231 (#1752's review).
    /// </remarks>
    private static double FarAnswer(double a, double b, (double X, double Y) point, bool upper)
    {
        (double x, double y) = point;
        double sum = a + b;
        // Logs from the complements and log1p's of the shapes' ratios: whole, Stirling's terms of 6e18 at a shape of 1.5e17
        // cancelled to 580 nats, and Math.Log of a point an ulp under one lost 24 (#1752's sweep).
        double logX = Beta.LogComplement(y, x);
        double logY = Beta.LogComplement(x, y);
        double ownTerm = a * logX;
        double otherTerm = b * logY;
        double ownRatio = (a - 0.5) * NearZero.Log1P(b / a);
        double otherRatio = (b - 0.5) * NearZero.Log1P(a / b);
        double logFront = ownTerm + otherTerm + ownRatio + otherRatio + (0.5 * Math.Log(sum)) - LogRootTwoPi + (1.0 / (12.0 * sum));
        double magnitude = Math.Abs(ownTerm) + Math.Abs(otherTerm) + Math.Abs(ownRatio) + Math.Abs(otherRatio) + 1.0;
        bool direct = x <= (a + 1.0) / (a + b + 2.0);
        double logSmall = direct
            ? logFront + LogTailOverFront((a, b), (x, y), logY)
            : logFront + LogTailOverFront((b, a), (y, x), logX);
        // A margin for the sum's rounding, a few ε of its terms' magnitude, which reach 1e15 nats where the shapes do.
        logSmall += FarMargin * magnitude;
        bool smallAsked = direct != upper;
        if (logSmall < LogHalfSmallest)
        {
            return smallAsked ? 0.0 : 1.0;
        }
        if (!smallAsked)
        {
            return logSmall < LogHalfUlpOfOne ? 1.0 : -1.0;
        }
        return logSmall < LogSmallestHeld ? double.NaN : -1.0;
    }

    /// <summary>An upper bound on <c>log(I_p(own, other)/front)</c>, front = <c>p^own q^other/B</c>, the small side's tail
    /// below its own mean: the integrand f, log-concave where both shapes reach one, lies under its tangent in logs at p, so
    /// <c>∫₀ᵖ f ≤ f(p)/g</c>, g = (own − 1)/p − (other − 1)/q, f(p) = front/(pq); else <c>(1 − t)^(other−1)</c> is at most
    /// <c>q^(other−1)</c> below one and one from it, so <c>I ≤ front/(own q)</c> or <c>front/(own q^other)</c>.</summary>
    /// <remarks>The bound min(1, q) alone undershot the tail past a second shape of one, and FisherSnedecorCdf(0.9946, 2e8,
    /// 2e8) read 0 for 6.4e-323 (#1752's review); DoubleOnlySweepTests' tails under 1e-280 check it against the exact path.</remarks>
    private static double LogTailOverFront((double Own, double Other) shapes, (double P, double Q) point, double logQ)
    {
        (double own, double other) = shapes;
        (double p, double q) = point;
        if (own >= 1.0 && other >= 1.0)
        {
            double slope = ((own - 1.0) / p) - ((other - 1.0) / q);
            if (slope > 0.0)
            {
                return -Math.Log(p * q * slope);
            }
        }
        return other < 1.0 ? -Math.Log(own * q) : -Math.Log(own) - (other * logQ);
    }

    /// <summary>The fraction's relative error at (a, b, x), measured and bounded from above: with A the shape on the side it
    /// runs and B the other, h = ab/(a + b) and z the point's distance from the mean in standard deviations,
    /// <c>4e-15 (A/B) √h/(1 + z²) + 3e-17 h</c>, and its first term's cancellation, ε times its condition number.</summary>
    /// <remarks>Its 1 + d·D cancels by about A/B, most near the mean: over 100,000 points against the exact path's
    /// double-double, the fraction's worst per decade of A/B and h lay under this, from 6e-11 at (A/B, h, |z|) near (1e3,
    /// 1e2, 0) to 1.1e-11 at A/B under one and h near 1e5. Its 1 + d₁ cancels near the switch point (a + 1)/(a + b + 2):
    /// StudentSf(1.732, 3e7) read 8.6e-12 off on the side of the shape ½ (spec 1752).</remarks>
    private static double FractionError(double a, double b, (double X, double Y) at, double deviation)
    {
        (double x, double y) = at;
        bool direct = x <= (a + 1.0) / (a + b + 2.0);
        (double own, double other, double point, double complement) = direct ? (a, b, x, y) : (b, a, y, x);
        double harmonic = a / (a + b) * b;
        return (FractionLoss * (own / other) * Math.Sqrt(harmonic) / (1.0 + (deviation * deviation)))
            + (FractionDrift * harmonic)
            + (FirstTermLoss * FirstTermCondition(own, other, point, complement));
    }

    /// <summary>The condition number of <c>1 + d₁</c> as <see cref="EvenFraction"/> forms it, from its two terms.</summary>
    private static double FirstTermCondition(double own, double other, double point, double complement)
    {
        double sum = own + other;
        (double first, double second) = point > 0.5 ? (1.0 - other, complement * sum) : (own + 1.0, -point * sum);
        return (Math.Abs(first) + Math.Abs(second)) / Math.Abs(first + second);
    }

    /// <summary>DiDonato and Morris's region, as <see cref="Beta"/> reads it: one shape from 1000, the other's cube under its
    /// square, on the side its expansion reads.</summary>
    private static bool InExpansion(double large, double small, double point) =>
        large >= ExpansionLargeShape && small * small * small <= large * large && point >= 0.5;

    /// <summary>The tail by the double forms, the upper as the reflection.</summary>
    private static double DoubleForms(double a, double b, double x, double y, bool upper, double deviation)
    {
        // S2234: as in Tail.
#pragma warning disable S2234
        // Shapes LopsidedRatio apart take BGRAT below: Temme's tail at dfs (3.9e144, 172188) read 3e-11 from the exact path's.
        if (a >= UniformShape && b >= UniformShape && !UniformBeta.Holds(a, b) && Math.Max(a, b) <= LopsidedRatio * Math.Min(a, b))
        {
            return upper ? UniformBeta.Regularized(b, a, y, x, -deviation) : UniformBeta.Regularized(a, b, x, y, deviation);
        }
        return upper
            ? Beta.RegularizedIncomplete(b, a, y, x, Beta.ShapeLogs.None, -deviation)
            : Beta.RegularizedIncomplete(a, b, x, y, Beta.ShapeLogs.None, deviation);
#pragma warning restore S2234
    }

    /// <summary><c>x^a y^b / B(a, b)</c>: log B, the inversion's or taken here, below a shape of 10, Stirling's past it.</summary>
    private static double Front(double a, double b, double x, double y, double logBeta) =>
        Beta.FastFront(a, b, x, y, Math.Min(a, b) < Beta.StirlingMinimumShape ? Cached(logBeta, a, b) : double.NaN);

    /// <summary>The front a tail gave, or Front's where a double form or a closed form gave none.</summary>
    private static double FrontOr(double front, double a, double b, (double X, double Y) point, double logBeta) =>
        double.IsNaN(front) ? Front(a, b, point.X, point.Y, logBeta) : front;

    /// <summary>The inversion's log B, taken once, or log B here where it holds none.</summary>
    private static double Cached(double logBeta, double a, double b) => double.IsNaN(logBeta) ? Beta.LogBeta(a, b) : logBeta;

    /// <summary>The tail where a shape is one: <c>I_x(1, b) = 1 − y^b</c> and <c>I_x(a, 1) = x^a</c>, each power taken on
    /// the side whose logarithm keeps its digits.</summary>
    private static double PowerTail(double a, double b, double x, double y, bool upper)
    {
        // S1244: Tail's closed-form shape.
#pragma warning disable S1244
        bool firstIsOne = a == 1.0;
#pragma warning restore S1244
        // y^b where the first shape is one, else x^a: the power is the upper tail in the first case, the lower in the second.
        double power = firstIsOne ? Power(y, x, b) : Power(x, y, a);
        double complement = firstIsOne ? -NearZero.Expm1(b * Beta.LogComplement(x, y)) : -NearZero.Expm1(a * Beta.LogComplement(y, x));
        return firstIsOne == upper ? power : complement;
    }

    /// <summary><c>side^exponent</c> by Math.Pow where the side is at most one half, else from the log of its complement.</summary>
    private static double Power(double side, double other, double exponent) =>
        side <= 0.5 ? Math.Pow(side, exponent) : Math.Exp(exponent * Beta.LogComplement(other, side));

    /// <summary><c>1/(a CF)</c>, A&amp;S 26.5.8's fraction for <c>I_x(a, b)</c> less its front, by Steed's method on its even
    /// part, each pair over one denominator; NaN where MaxPairs pass unsettled.</summary>
    /// <remarks>
    /// <c>1/(1 + d₁/(1 + d₂/(1 + …)))</c>'s even part is <c>1/(1 + d₁ − d₁d₂/(1 + d₂ + d₃ − d₃d₄/(1 + …)))</c>. With
    /// <c>u = a + 2k</c> the pair's quotients share <c>(u − 1)u(u + 1)</c>, so the step is one division. <c>1 + d₁</c> is
    /// <c>(1 − b + y(a + b))/(a + 1)</c> past x = ½, where <c>d₁</c> nears −1 and the sum cancelled 5e-11 of the tail at
    /// dfs (8, 602232) (spec 1752).
    /// </remarks>
    private static double EvenFraction(double a, double b, double x, double y)
    {
        double sum = a + b;
        double steed = (a + 1.0) / (x > 0.5 ? (1.0 - b) + (y * sum) : (a + 1.0) - (x * sum));
        // d1 as its numerator over its denominator: -(a + b) x over a + 1.
        double previousNumerator = -sum * x;
        double previousDenominator = a + 1.0;
        double increment = steed;
        double value = steed;
        for (int k = 1; k <= MaxPairs; k++)
        {
            double u = a + (2.0 * k);
            double evenNumerator = k * (b - k) * x;
            double oddNumerator = -(a + k) * (sum + k) * x;
            double common = (u - 1.0) * u * (u + 1.0);
            double partial = common + (evenNumerator * (u + 1.0)) + (oddNumerator * (u - 1.0));
            double alphaDenominator = previousDenominator * ((u - 1.0) * u);
            double head = partial * alphaDenominator;
            double reciprocal = 1.0 / (head + (-previousNumerator * evenNumerator * common * steed));
            steed = common * alphaDenominator * reciprocal;
            increment *= (head * reciprocal) - 1.0;
            double next = value + increment;
            // S1244: Steed's stopping rule, the increment under half an ulp of the sum.
#pragma warning disable S1244
            if (next == value)
#pragma warning restore S1244
            {
                return value / a;
            }
            value = next;
            previousNumerator = oddNumerator;
            previousDenominator = u * (u + 1.0);
        }
        return double.NaN;
    }

    /// <summary>The point and its complement where <c>I_x(a, b)</c> is <paramref name="lower"/> and one less it
    /// <paramref name="upper"/>, the smaller target kept; (NaN, NaN) where the iteration does not settle.</summary>
    /// <remarks>
    /// Halley's step on the kept tail, <c>−g/(g′ − g g″/(2g′))</c> with <c>g″/g′ = (a − 1)/x − (b − 1)/y</c>, the smaller of x
    /// and y moved and the other one less it, inside the bracket the residuals' signs keep, bisecting where a step leaves
    /// it. It stops where the step is under 2^-50 of the small side, or the error Halley's leaves is under 2^-53 of it.
    /// </remarks>
    private static (double X, double Y) Invert(double lower, double upper, double a, double b, (double X, double Y) seed, double logBeta)
    {
        (double, double) failed = (double.NaN, double.NaN);
        bool keptUpper = upper < lower;
        double target = keptUpper ? upper : lower;
        (double x, double y) = seed;
        // A seed Accepted refuses, Student's beyond |t| = 1e140 at df near one, ends before iterating: after, it cost 2.6 times
        // the exact path (#1752's review).
        if (!(target >= SmallestHeld && Accepted(x, y).X >= 0.0))
        {
            return failed;
        }
        var bracket = new Bracket(keptUpper);
        for (int i = 0; i < MaxSteps; i++)
        {
            double tail = TailWithFront(a, b, x, y, keptUpper, (double.NaN, logBeta, false), out double front);
            double residual = tail - target;
            if (double.IsNaN(residual))
            {
                return failed;
            }
            bracket.Narrow(x, y, residual);
            // A residual of zero steps by zero, which settles the root.
            (double step, double reach) = HalleyStep(a, b, x, y, (tail, target), FrontOr(front, a, b, (x, y), logBeta), keptUpper);
            (double nextX, double nextY, double relative) = Stepped(x, y, step);
            if (relative <= SettledStep || reach <= PredictedError)
            {
                // Settled: the point cannot move further, so an unconfirmed root is the exact path's at once.
                return Confirmed(a, b, (nextX, nextY), keptUpper, target, logBeta) ? Accepted(nextX, nextY) : failed;
            }
            (x, y) = bracket.Holds(nextX, nextY) ? (nextX, nextY) : bracket.Middle();
        }
        return failed;
    }

    /// <summary>Whether the tail at a settled root lies within ResidualTolerance of the target, or within UlpReach of what
    /// one ulp of its small side moves the tail, the bound the quantile promises: the steps alone bound none, and at dfs past
    /// 1e12 one ulp of x moved the tail 1e-8, which a fixed 2e-11 never met (#1752's review).</summary>
    private static bool Confirmed(double a, double b, (double X, double Y) root, bool keptUpper, double target, double logBeta)
    {
        double tail = TailWithFront(a, b, root.X, root.Y, keptUpper, (double.NaN, logBeta, false), out double front);
        front = FrontOr(front, a, b, root, logBeta);
        double small = Math.Min(root.X, root.Y);
        double ulpMove = front / (root.X * root.Y) * (TailInversion.NextUp(small) - small);
        return Math.Abs(tail - target) <= Math.Max(ResidualTolerance * target, UlpReach * ulpMove);
    }

    /// <summary>A settled root, or (NaN, NaN) where its small side falls under SmallestHeld and keeps too few digits for the
    /// statistic formed from it.</summary>
    private static (double X, double Y) Accepted(double x, double y) =>
        x >= SmallestHeld && y >= SmallestHeld ? (x, y) : (double.NaN, double.NaN);

    /// <summary>The point <paramref name="step"/> along x, moved on its small side and the other one less it, and the step
    /// relative to that side.</summary>
    private static (double X, double Y, double Relative) Stepped(double x, double y, double step)
    {
        if (x <= y)
        {
            double movedX = x + step;
            return (movedX, 1.0 - movedX, Math.Abs(step) / x);
        }
        double movedY = y - step;
        return (1.0 - movedY, movedY, Math.Abs(step) / y);
    }

    /// <summary>Halley's step on the kept tail <paramref name="at"/> its target, Newton's on its log far from it, Newton's where the correction passes
    /// one half, and the error it leaves relative to the small side s: Halley's <c>(c₂² − c₃) e³</c>, <c>c_k = g⁽ᵏ⁾/(k! g′)</c>,
    /// at the step for e, four times over; +∞ after a Newton step.</summary>
    /// <remarks>With <c>r = (a − 1)/x − (b − 1)/y</c>, <c>g″/g′ = r</c> and <c>g‴/g′ = r² − (a − 1)/x² − (b − 1)/y²</c>, each
    /// taken times s or s², so nothing in them leaves the doubles: <c>x²</c> underflowed below 1.5e-162 and read NaN.</remarks>
    private static (double Step, double Reach) HalleyStep(double a, double b, double x, double y, (double Tail, double Target) at, double front, bool keptUpper)
    {
        double small = Math.Min(x, y);
        double density = front / (x * y);
        double slope = keptUpper ? -density : density;
        double residual = at.Tail - at.Target;
        // Twice or half the target away, Newton on log T: on T it stepped some two nats a tail, and at dfs (466, 5.5e12) a
        // tail of 6e-35 for a target of 1e-26 spent all of MaxSteps (spec 1752).
        if (at.Tail > 0.0 && (at.Tail > 2.0 * at.Target || 2.0 * at.Tail < at.Target))
        {
            return (-Math.Log(at.Tail / at.Target) * at.Tail / slope, double.PositiveInfinity);
        }
        double newton = residual / slope;
        double towardX = small / x;
        double towardY = small / y;
        double ratio = ((a - 1.0) * towardX) - ((b - 1.0) * towardY);
        double curvature = 0.5 * (newton / small) * ratio;
        if (!(Math.Abs(curvature) < 0.5))
        {
            return (-newton, double.PositiveInfinity);
        }
        double step = -newton / (1.0 - curvature);
        double third = (ratio * ratio) - ((a - 1.0) * towardX * towardX) - ((b - 1.0) * towardY * towardY);
        double constant = Math.Abs((0.25 * ratio * ratio) - (third / 6.0));
        double relative = Math.Abs(step / small);
        return (step, PredictionMargin * constant * relative * relative * relative);
    }

    /// <summary>The bracket the residuals' signs keep, in x with its complement at each end, judged and halved on the small
    /// side: on both, a point whose large side rounded to one sat on the starting end and every step was refused, and
    /// StudentQuantile(1e-200, 1.5) fell to the exact path (spec 1752).</summary>
    private struct Bracket(bool keptUpper)
    {
        // An end this many times the other is halved geometrically: a root at 1e-266 from 0.5 is some 880 arithmetic halvings.
        private const double GeometricSpan = 4.0;

        private readonly bool _keptUpper = keptUpper;
        private double _lowX;
        private double _lowY = 1.0;
        private double _highX = 1.0;
        private double _highY;

        /// <summary>The end <paramref name="x"/> replaces: the kept tail rises with x on the lower side, falls on the upper.</summary>
        internal void Narrow(double x, double y, double residual)
        {
            if ((residual < 0.0) != _keptUpper)
            {
                (_lowX, _lowY) = (x, y);
            }
            else
            {
                (_highX, _highY) = (x, y);
            }
        }

        /// <summary>Whether a point lies strictly inside, judged on its small side, which the ends hold exactly too.</summary>
        internal readonly bool Holds(double x, double y) => x <= y ? x > _lowX && x < _highX : y > _highY && y < _lowY;

        /// <summary>The middle, on whichever side of the bracket is small, the other one less it.</summary>
        internal readonly (double X, double Y) Middle()
        {
            if (_lowX + _highX <= 1.0)
            {
                double x = Halved(_lowX, _highX);
                return (x, 1.0 - x);
            }
            double y = Halved(_highY, _lowY);
            return (1.0 - y, y);
        }

        /// <summary>The geometric mean of two positive ends GeometricSpan or more apart, else the arithmetic one.</summary>
        private static double Halved(double near, double far) =>
            near > 0.0 && far > GeometricSpan * near ? Math.Sqrt(near) * Math.Sqrt(far) : 0.5 * (near + far);
    }

    /// <summary>Where Halley's iteration starts for the beta root at <paramref name="lower"/> and <paramref name="upper"/>:
    /// the closed form where a shape is one, the small-x series where its argument is small, else Cornish and Fisher's
    /// expansion about the normal quantile to the kurtosis, else the crude split of Meta.Numerics' inverter.</summary>
    private static (double X, double Y) Seed(double lower, double upper, double a, double b, double logBeta)
    {
        bool keptUpper = upper < lower;
        double target = keptUpper ? upper : lower;
        // Solved on the kept side's own variable: the upper tail of I_x(a, b) is the lower of I_y(b, a).
        (double first, double second) = keptUpper ? (b, a) : (a, b);
        (double own, double other) = SeedOnSide(target, first, second, logBeta);
        return keptUpper ? (other, own) : (own, other);
    }

    /// <summary>A seed for <c>I_s(a, b) = target</c>, the target at most one half, with its complement.</summary>
    private static (double S, double Complement) SeedOnSide(double target, double a, double b, double logBeta)
    {
        // S1244: the shapes whose tail is a power, inverted exactly.
#pragma warning disable S1244
        if (a == 1.0)
        {
            // 1 − (1 − s)^b = target: 1 − s = (1 − target)^(1/b).
            double complement = Math.Exp(NearZero.Log1P(-target) / b);
            return (-NearZero.Expm1(NearZero.Log1P(-target) / b), complement);
        }
        if (b == 1.0)
        {
            double s = Math.Pow(target, 1.0 / a);
            return (s, s <= 0.5 ? 1.0 - s : -NearZero.Expm1(Math.Log(target) / a));
        }
#pragma warning restore S1244
        // The leading term x^a / (a B) and its next order, (b − 1)/(a + 1) w, while w is small against both shapes.
        double w = Math.Exp((Math.Log(a * target) + logBeta) / a);
        if (w < 0.25 && b * w < 0.25)
        {
            double s = w * (1.0 + ((b - 1.0) / (a + 1.0) * w));
            return (s, 1.0 - s);
        }
        if (a >= 1.0 && b >= 1.0)
        {
            (double s, double complement) = CornishFisher(target, a, b);
            if (s > 0.0 && complement > 0.0)
            {
                return (s, complement);
            }
        }
        return Crude(target, a, b);
    }

    /// <summary>The beta quantile by Cornish and Fisher's expansion to the excess kurtosis, from the mean and the standard
    /// deviation, the complement from the other mean; either end non-positive where it falls outside (0, 1).</summary>
    private static (double S, double Complement) CornishFisher(double target, double a, double b)
    {
        double sum = a + b;
        double z = Ndtri.Of(target);
        double z2 = z * z;
        double deviation = Math.Sqrt(a / sum * (b / sum) / (sum + 1.0));
        double skew = 2.0 * (b - a) * Math.Sqrt(sum + 1.0) / ((sum + 2.0) * Math.Sqrt(a * b));
        double difference = a - b;
        double kurtosis = 6.0 * ((difference * difference * (sum + 1.0)) - (a * b * (sum + 2.0))) / (a * b * (sum + 2.0) * (sum + 3.0));
        double w = z + ((z2 - 1.0) * skew / 6.0) + ((z2 - 3.0) * z * kurtosis / 24.0) - (((2.0 * z2) - 5.0) * z * skew * skew / 36.0);
        double shift = deviation * w;
        return ((a / sum) + shift, (b / sum) - shift);
    }

    /// <summary>The root of the side whose mass the target falls in, each side's mass approximated by its leading power at
    /// the mean, in logs; Meta.Numerics' crude inverter.</summary>
    private static (double S, double Complement) Crude(double target, double a, double b)
    {
        double sum = a + b;
        double logLeft = (a * Math.Log(a / sum)) - Math.Log(a);
        double logRight = (b * Math.Log(b / sum)) - Math.Log(b);
        double logTotal = Math.Max(logLeft, logRight) + NearZero.Log1P(Math.Exp(-Math.Abs(logLeft - logRight)));
        if (Math.Log(target) < logLeft - logTotal)
        {
            double s = Math.Exp((Math.Log(a * target) + logTotal) / a);
            return (s, 1.0 - s);
        }
        // One less the target, at least one half here, from the right side's power.
        double complement = Math.Exp((Math.Log(b * (1.0 - target)) + logTotal) / b);
        return (1.0 - complement, complement);
    }
}
