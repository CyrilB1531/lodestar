# Process.Cdist

Scores every query against every choice, at `rapidfuzz.process.cdist` parity.

<!-- docs-declaration -->

```csharp
public static ScoreMatrix Cdist(IReadOnlyList<string> queries, IReadOnlyList<string> choices, Func<string, string, double> scorer = null, double scoreCutoff = 0)
```

**Parameters** — `queries` are the rows and `choices` the columns, a null choice scoring `0` in
every row, as rapidfuzz's own scorers score `None`, and a null query in every column, as its
`WRatio` does — its default `ratio` reads uninitialised memory for a `None` query. Neither reaches
the scorer, a caller's included, where rapidfuzz hands `None` to a Python one
([#1233](https://github.com/CyrilB1531/lodestar/issues/1233)). `scorer` returns a similarity in
`[0, 100]`; `null` takes [`Fuzz.Ratio`](fuzz-ratio.md). `scoreCutoff` is the minimum score reported
— a cell below it reads `0` rather than being dropped, and on the default scorer it is also what
lets a pair of a query not packed into a SIMD lane be rejected on its lengths alone.

**Returns** — a [`ScoreMatrix`](scorematrix.md) of `queries.Count` rows by `choices.Count` columns.

**Exceptions** — `ArgumentNullException` when either list is null. `ArgumentOutOfRangeException`
when the matrix would hold more scores than one array holds — `Array.MaxLength`, `0x7FEFFFFF` before
.NET 6 ([#1614](https://github.com/CyrilB1531/lodestar/issues/1614)).

**Example** — three queries against four choices, read by the pair that matters.

```csharp
using Lodestar.Fuzzy;

string[] queries = ["new york", "boston", "atlanta falcons"];
string[] choices = ["new york mets", "boston red sox", "atlanta braves", "brooklyn nets"];

ScoreMatrix scores = Process.Cdist(queries, choices);

int rows = scores.Rows;                              // => 3
int columns = scores.Columns;                        // => 4
double bostonAgainstItsOwn = Math.Round(scores[1, 1], 4);   // => 60

// A cutoff zeroes the cell: "boston" cannot reach 90 against a choice more than twice its
// length, whatever the letters are.
ScoreMatrix strict = Process.Cdist(queries, choices, scoreCutoff: 90);
double bostonUnderCutoff = strict[1, 1];             // => 0
```

**Remarks — the default scorer is [`Fuzz.Ratio`](fuzz-ratio.md), and
[`Process.Extract`](process-extract.md)'s is [`Fuzz.WRatio`](fuzz-wratio.md).** That
inconsistency is deliberate: `rapidfuzz.process.cdist` defaults to `fuzz.ratio` where
`rapidfuzz.process.extract` defaults to `WRatio`, and a caller porting a `cdist` call is the
caller this member exists for. **Pass the scorer explicitly** if you want the two members of this
package to agree, and read the
[Python equivalence table](../../../equivalence.md) for the other two spellings that differ.

**The cutoff zeroes rather than filters**, which is again the reference's meaning and the opposite
of [`Extract`](process-extract.md)'s. A matrix has a cell for every pair whatever it scores, so
there is nothing to drop; what a cutoff can do is refuse to report a score, and `0` is how both
sides say that.

**The default scorer builds a query's table once, not once per pair, up to 128 Latin-1 units.**
On .NET 10 with a vector unit, a query of 1 to 64 Latin-1 units takes one lane of a SIMD register
beside others of its width, so one pass over a choice scores the whole batch — the shape `cdist`
takes — where enough queries share that width to pay for the register tables: never one alone,
two from about 50 choices, more from fewer. Every other query, and every query on netstandard2.0
or where no vector unit is, holds an [`IndelPattern`](../../text/distances/indelpattern.md) across
a row of three choices or more, which keeps the table up to 128 Latin-1 units and scores a longer
or wider query pair by pair; a row of fewer choices calls [`Ratio`](fuzz-ratio.md) on each. Each cell is the same
integer as [`Ratio`](fuzz-ratio.md)'s, through the same expression, so the matrix is bit for bit
the pairwise one.

**A cutoff skips a pair only where a bound proves it cannot reach it.** An Indel edit moves one
character, so a pair's ratio cannot exceed `100 × (1 − |la − lb| / (la + lb))`, and the ceiling is
exact where it binds: a pair scoring the cutoff to the last bit survives. `"cat"` against
`"the cat sat on the mat"` has a ceiling of 24 and a ratio of 24. A query not packed into a lane skips
such a pair unscanned; a packed batch scans every choice anyway, since one bound cannot stop the
other lanes. [`WRatio`](fuzz-wratio.md) holds the query's sorted tokens across its row and skips
a pair whose lengths bound every one of its terms under the cutoff, or stops one once the terms it
has computed, the plain ratio and then the partial ratio, and the bound on the rest are all under it.

**Any other scorer has every pair scored**, because the bound holds for no other member of
[`Fuzz`](fuzz.md): the same pair is 100 under [`PartialRatio`](fuzz-partialratio.md) and under
[`TokenSetRatio`](fuzz-tokensetratio.md). Only the two delegates of this package are recognised,
and a lambda that merely calls [`Ratio`](fuzz-ratio.md) is not one of them — the gate errs
towards scoring the pair, since a missed rejection is slower and a wrong one is wrong.

**Ahead of the reference on both kinds of scorer, with one exception, and ahead of the
maintained .NET incumbent's own `Process.Cdist`.** The exception is a matrix of a few hundred
kilobytes, 200 a side over phrases of one to six words, which is fresh large-object memory each
call: faulting its pages in costs as much as the scan. The numbers, with their machine and window, are on the package's
[performance page](https://github.com/CyrilB1531/lodestar/blob/main/src/Lodestar.Fuzzy/performance.md).

**Applies to** — net10.0, netstandard2.0.

**See also** — [`ScoreMatrix`](scorematrix.md), [`Process.Extract`](process-extract.md),
[`Fuzz`](fuzz.md), the [matching index](../matching.md), the
[Python equivalence table](../../../equivalence.md).
