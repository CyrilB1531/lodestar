---
status: accepted
supersedes: []
amends: []
applies: []
---
# 0003 — The package layout: tiers, boundaries and edges

**Status:** accepted · **Date:** 2026-12-03

## Context

Seventeen records of the first numbering decided, one lot at a time, where a capability lives and
what it may carry: `0016` put the metrics outside the text package, `0071` moved `CsrMatrix` out
from under it, `0076` stated the tier rule, `0081` kept a numerical layer internal, `0089` opened
the interop tier, `0095` published four of that layer's members with `0097` and `0098` publishing a
fifth and a sixth under the same rule, `0096` gave ordinary least squares a package while `0111`,
`0119` and `0124` refused one to the generalized linear model, the explained variance and the Cox
model, `0100` and `0101` (amended by `0103`) added the last two satellites, and `0138` and `0139`
took two edges. Read singly they answer one lot each; read together they are one axis, and this
record is that axis. A bare four-digit number names a record of the first numbering, which reads at
`git show 53af23c2:docs/decisions/`; a record of this numbering is always cited as a linked
*decision NNNN*.

`tools/check_nuspec_dependencies.py`'s `EXPECTED` is the authority on the shipped graph, because
`dotnet pack` derives a package's dependencies from what restore resolved rather than from anything
a human wrote. Each edge is asserted there per target framework and per version range, and
`CLAUDE.md`'s package table and edge count follow it under `tools/check_claude_md_packages.py`.
This record states the rules that decide a package, a tier and an edge, and lists none of them.

## Decision

### (a) A capability earns its own package when its audience is distinct, and otherwise it is a namespace

**A split is licensed by a distinct dependency profile, a distinct audience or a distinct release
cadence, never by tidiness, and the audience test is the one that decides most lots: a package is
earned when a caller who wants the new capability wants none of what the neighbouring package
already holds.**

`0016` applied it before the vocabulary existed. A confusion matrix takes `int` labels and `double`
weights and would work identically for a model that never saw a string, so the metrics could not be
a namespace in the text package — and the split is cheapest at the moment a package has no users,
because moving a published type is a break for every consumer that referenced it. `0096` applied it
to ordinary least squares against ten hypothesis-test families: a caller who wants a regression
table wants none of them, and a caller running a Kruskal-Wallis wants no QR.

The same test refuses a package three times, which is what keeps it a test rather than a habit:

- `0111` measured the generalized linear model against all three criteria and found none distinct —
  the same external dependencies and the same edges as ordinary least squares, a caller who wants
  *more of the same* table rather than none of it, no cadence of its own, and a least-squares core
  both halves call. It belongs beside the OLS it was built next to.
- `0119` put the explained variance in `Lodestar.Decomposition` rather than `Lodestar.Preprocessing`,
  because that package's subject is the decompositions this repository writes by hand, and the
  adjacency argument for the pipeline package would have cost either a second copy of the
  eigensolver or a whole edge for one member.
- `0124` kept the Cox model in `Lodestar.Survival`: its caller holds the same censored durations a
  Kaplan-Meier curve is fitted on, and usually fits the curve first.

### (b) Three tiers, and the tier is decided by what the package carries, not by what it does

**A core package carries no external dependency (`0076`). A satellite carries the one dependency
that is its whole reason to be a package, and is named for it. The interop tier is
`Lodestar.Extensions.<Dependency>`, and it may take a dependency a core package refused (`0089`).**

`0076` made the tier a rule a script can check: an ONNX embedder belongs in a `Lodestar.Onnx` named
after `Microsoft.ML.OnnxRuntime`, so `dotnet add package Lodestar.Embeddings` never restores a
native runtime. The `netstandard2.0` polyfills and `System.Text.Json` are not external dependencies
for this rule: they are shims for what is in-box on `net10.0`, so a package carrying them offers
one API at two implementations rather than a second thing to install.

`0089` settled the case where the two halves of the rule pull apart. `Lodestar.Decomposition`
refused `MathNet.Numerics` on freshness because it was choosing a dependency to **compute with**,
and a stale library there is a liability its users inherit without asking.
`Lodestar.Extensions.MathNet` takes the same dependency because it is choosing one to **convert
to**: its entire value is that the caller already holds those types, so refusing would protect
nobody. What a
satellite may not do is reach for a stale dependency to *implement* something.

**A framework floor is a permission, not an obligation.** A satellite or an interop package ships
the default pair when its dependency does. When the dependency publishes **no** `netstandard2.0`
asset — an absence upstream rather than a gap a polyfill closes — the package takes the lowest
standard the dependency does publish, with its own `netstandard` mirror so the second assembly is
executed rather than merely compiled. For ILGPU that is `net10.0;netstandard2.1`, reaching .NET 8,
Mono and Unity; `net10.0` alone, `0101`'s first answer, loses, because it drops runtimes the
dependency itself serves. **Nothing under `src/` may depend on `Lodestar.Gpu`**, so the SIMD path
stays the only path a `netstandard2.0` caller has, and stays complete.

### (c) A package publishes what a named caller outside it needs, and no more

**An internal layer opens one member at a time, each time a second package names it, because
publishing later is always available and unpublishing never is.**

`0081` kept `Lodestar.Stats`' numerical layer internal and refused a public `Lodestar.Stats.Special`
namespace: each member would become a parity promise in its own right, with its own reference page,
its own `wiki-map.json` row, its own use in the packaging sample and its own corpus at a tolerance a
general-purpose caller would need rather than the one its first callers happen to need. It wrote
its own escape hatch, and `0095` is the precedent for spending it: a tail and a quantile of the
Student and F laws and the Householder QR, opened for the OLS table. `0097` and `0098` **apply**
that rule without amending it, for the chi-squared tail the log-rank test needs and the normal
quantile the Kaplan-Meier log-log bound needs, after the obvious substitute — a large-`df` Student
quantile — was measured and floored at about `9e-9`, which the transform pushes past the `1e-9` the
corpora are compared at. `0124` is the same rule read from the other side: a caller whose members
are already public publishes nothing new.

Publishing is also where a member's name is tested: a published quantile or tail carries the sign
and the side of the printed tables, whatever the internal function it calls computes.

A function published this way stays in the package that owns it, and its neighbour takes an edge:
a numerical layer does not move to `Lodestar.Abstractions` (`0081`, generalised by `0095`), and (e)
says why nothing that computes ever does.

### (d) An edge is taken rather than a member copied, and it is declared in every place that states the graph

**A member another `Lodestar` package publishes is depended on, not copied; where depending would
make a cycle, the member moves to `Lodestar.Abstractions` instead (`0138`, `0071`).**

`0071` is the move: `CsrMatrix` and `SparseNorm` left `Lodestar.Text` because a package wanting a
sparse matrix and two products would otherwise have taken the distances, the phonetics, the
stemmers, the tokenizers, the vectorizers, the persistence layer and `System.Text.Json` with it.
`0138` is the precedent for the ordinary case — `RobustScaler(unit_variance=True)` divides by a
normal quantile this repository already publishes and tests against `scipy`, and two copies drift.
`0139` applied it the same week, and recorded the thing worth recording: **a second edge in the
same package inside one lot needs no fresh argument, while a first edge from another package still
earns its own reasoning.**

An edge is declared in the `EXPECTED` entry of `tools/check_nuspec_dependencies.py`, in
`CLAUDE.md`'s table and edge count, in the `.csproj`, and in the `netstandard` mirror as a
`ProjectReference` of its own, because `SetTargetFramework` does not cross a `PackageReference`.
The `.csproj` reference is the one
[decision 0001](0001-the-foundations-target-frameworks-comparison-unit-persistence-and-versioning.md)
sets: a `ProjectReference` until the packages are on nuget.org, and a `PackageReference` on a
published floor after, when the depended-on package ships before the consumer's next release,
never after.

**An edge is not a decision, and this record does not list them.** A list here would be wrong the
day the next edge landed. A new edge — a first one from its package or not — earns a record
only when it changes a rule stated here.

### (e) `Lodestar.Abstractions` holds the public data types, and no code

**`Lodestar.Abstractions` holds the public types, enums, interfaces and data-transfer objects the
packages declare, and no code: no logic, no validation, no numerical layer.** A type belongs there
when every member the compiler did not write is absent — no hand-written accessor, setter,
constructor body or method, no non-public member, and nothing it names that stays behind — with
one allowance: a structural `Equals`/`GetHashCode`, comparing the type's own collections by value,
together with the shared `ValueEquality` helper it calls, which the package then compiles. Interface
members may be abstract; none may have a body. The test runs on the IL, not on a reading of the
source, so it is a rule rather than a judgement.

**One exception by name: `CsrMatrix`, `SparseNorm`, the products `0071` moved with them and the
`ElementWise` helper that implements those products** stay the sparse primitive they are, code
included. `CsrMatrix.CreateUnchecked`, the factory `Lodestar.Text`'s vectorizers call to skip a
validation their output does not need, is public for the reason the next paragraph gives. No other
type in the package carries logic.

**`Lodestar.Abstractions` grants no `InternalsVisibleTo`** — to `Lodestar.Text` or to its own tests.
A package every other one depends on cannot also let one of them read its internals: the grant is
what would force the package to refuse shared helpers (#440), and an internal a published consumer
was compiled against becomes a contract nothing versions.

**A type keeps its namespace and changes its assembly.** A type moved here keeps its full name —
[`Lodestar.Stats.NanPolicy`](../reference/stats/nanpolicy.md) compiled into
`Lodestar.Abstractions.dll` is still `Lodestar.Stats.NanPolicy` — and the package it left declares
`[assembly: TypeForwardedTo(...)]` for it. An unchanged full name is what lets a forwarder keep both
binary and source compatibility, and it keeps a name two packages declare apiece from colliding.
Only `CsrMatrix` and `SparseNorm` live in the `Lodestar.Abstractions` namespace.

**What stays in its package:** a result with no public constructor, whose construction is the
algorithm's; a data type that validates in its setters or its constructor; a type with a computed
member, or one that reaches an internal of its package; and any type that names one of those.

Three alternatives lose:

- **Flattening into the `Lodestar.Abstractions` namespace.** A changed full name defeats a
  forwarder, so every moved type would break its callers at source and at run time, and names two
  packages share would collide.
- **The exchange rule** — `Lodestar.Abstractions` holding only the types two packages exchange,
  epoch 2's text. A type's home would depend on whether a second package had named it yet, and it
  would move the day one did.
- **Admitting data types that validate.** The package would carry code, and "no code" would stop
  being something the IL can check.

Merging or renaming the types two packages both declare is left to 1.0.

## Consequences

- `tools/check_nuspec_dependencies.py`'s `EXPECTED` remains the authority: an unexpected dependency
  fails as loudly as a missing one, and so does a moved version range. `CLAUDE.md`'s package table
  and edge count follow it, and `tools/check_claude_md_packages.py` fails when they drift.
- A new edge, and a further member published from `Lodestar.Stats`' numerical layer to a named
  caller, are routine under (c) and (d); either needs a record only if it changes a rule here.
- Every package that declares a public data type takes an edge to `Lodestar.Abstractions`, so
  changing such a type is a two-package change, which is the price of (e).
- A namespace spans two assemblies, so whatever reads a namespace's types — the reference gate, the
  sample coverage check — reads both.
