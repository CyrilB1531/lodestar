# Process.Extract

The best candidates, ranked.

<!-- docs-declaration -->

```csharp
public static IReadOnlyList<ExtractResult> Extract(string query, IEnumerable<string> choices, Func<string, string, double> scorer = null, int? limit = 5, double scoreCutoff = 0)
```

**Parameters** — `query` is what to match; a null one matches nothing. `choices` are the candidates,
a null one skipped with its index kept. Both follow rapidfuzz's `None`
([#1233](https://github.com/CyrilB1531/lodestar/issues/1233)). `scorer` is the scoring function,
[`Fuzz.WRatio`](fuzz-wratio.md) when omitted. `limit` caps how many come back, `5` by default and
`null` for all of them. `scoreCutoff` drops anything scoring below it.

**Returns** — `IReadOnlyList<ExtractResult>`, best first, at most `limit` long.

**Exceptions** — `ArgumentNullException` when `choices` is null, and `ArgumentOutOfRangeException`
when `limit` is negative — neither when `query` is null, which answers an empty list first, as
rapidfuzz does. A `limit` of `0` returns an empty list.

**Example** — the two best of four candidates.

```csharp
using Lodestar.Fuzzy;

string[] choices = ["apple pie", "apple tart", "banana bread", "cherry pie"];

IReadOnlyList<ExtractResult> best = Process.Extract("apple pie", choices, limit: 2);

int returned = best.Count;  // => 2
string first = best[0].Choice;  // => apple pie
int where = best[0].Index;  // => 0
```

**Remarks** — the default `limit` of `5` is rapidfuzz's, and it is a **cap rather than a
guarantee**: fewer come back when fewer clear the cutoff, and passing `null` returns every
candidate ranked, which on a large list is the expensive call.

`scoreCutoff` drops the candidates below it. Under the two scorers of this package,
[`Fuzz.WRatio`](fuzz-wratio.md) and [`Fuzz.Ratio`](fuzz-ratio.md), it also makes the scoring
faster: a candidate that a bound proves cannot clear the cutoff or beat the least result the
`limit` holds — a bound on its lengths, on its plain ratio or, under `WRatio`, on its partial
ratio — is not scored in full, except under `Ratio` over a collection known to hold fewer than
three, where the query's table costs more than it saves. Only the method group is recognised: a
lambda that calls `Fuzz.WRatio`, like any other scorer, is called for every candidate.
For rapidfuzz's scores on text outside the BMP, pass a code-point scorer, such as
`(q, c) => Fuzz.WRatio(q, c, TextElement.CodePoint)`.

Each result carries its `Index`, which is how a match is traced back to the record it came from
rather than to the string.

**Applies to** — net10.0, netstandard2.0.

**See also** — [`Process.ExtractOne`](process-extractone.md),
[`ExtractResult`](extractresult.md).
