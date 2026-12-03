---
status: accepted
supersedes: []
amends: []
applies: []
---
# 0004 — What is written here and what is delegated

**Status:** accepted · **Date:** 2026-12-03

## Context

This project's thesis is a claim about .NET, and a claim about .NET has to be checked rather than
assumed. Nineteen records of the first numbering answered it one capability at a time — the
tokenizer, the sparse decomposition, the explained variance, the GLM, the forecast, the clustering
algorithms, the splitters, the kNN kernel — and later readings answered it for numpy's legacy
generator ([#1157](https://github.com/CyrilB1531/lodestar/issues/1157)) and for the vector
autoregression, instrumental variables and panel regression
([#1219](https://github.com/CyrilB1531/lodestar/issues/1219)). This record is the axis, with one
row per capability decided. A bare four-digit number names a record of the first numbering, which reads at
`git show 53af23c2:docs/decisions/`; a record of this numbering is always cited as a linked
*decision NNNN*. In the *from* column, an issue number names the reading or the work that decided
the row, on the date the row gives.

**The method**, in the order it is applied:

1. **Check this repository first.** A roadmap once proposed a metrics phase that had already
   shipped.
2. **Read the incumbent's exported surface, never its README.** A `MetadataLoadContext` over the
   package's own assemblies, with a named counting basis (`tools/survey.cs`). A search of NuGet
   alone closed two lots that a reading then reopened, and reopened two the search had left open.
3. **Read the licence from the package**, not from the repository, and record an empty search
   rather than omitting it.
4. **Name the target frameworks.** A library that installs only on `net8.0` answers nothing for the
   `netstandard2.0` half of what ships here.
5. **Date the reading.** A verdict is a statement about what was published on the day it was read:
   2026-08-30 to 2026-09-16 for the first numbering's rows, and the day its row names for the
   others.

Three readings corrected an earlier one, which is why the method has the shape it has. `0074`
replaced `0059`'s NuGet searches with a reading of what the packages export. `0129` withdrew three
absence claims, amending `0105` and `0116`. `0140` measured `0060`'s question on a named machine and
reversed its direction. What follows states the corrected verdict, not the first one.

## Decision

**Native code is written only where .NET has no maintained equivalent at the reference's parity,
and no Python runs at runtime. Measured package by package, that gap is consistently the apparatus
around a computation rather than the computation.** The tokenizer loader and not its encoder, the
regression's inference table and not its coefficients, the time-series diagnostics and not the
forecast, sparse decomposition and not dense.

A capability is decided by three questions, in this order.

**Is there a free, permissively licensed, maintained .NET incumbent at the reference's parity, on
every framework this repository ships?** All five clauses bind. Accord's GLM is complete and
LGPL-2.1. `Numerics.NET` carries the time-series diagnostics and is commercial. NumFlat's PCA and
Gaussian mixture are MIT and install on `net8.0` alone. `cs-glm` has a real stack and cannot be
consumed as published. `Cortex.TimeSeries`' `ARIMA` returns a pure autoregression's coefficients
under an ARIMA name. Each is a different reason, and none of them is a judgement of quality.

**Is there a parity target that pins its own answer at the tolerance a corpus is compared at?** The
corpora agree at `1e-9`. A reference whose own optimisers disagree with each other by more than
that cannot be frozen: what a corpus would record is one optimiser's stopping point, and a correct
implementation reaching a better optimum would fail it. This is what separates the multinomial
logit from the ordered model, and `PanelOLS` from `MixedLM`, with no appeal to how useful either
is.

**Is there a caller?** A void that is real, provable and unclaimed is recorded and left until one
appears. Publishing later is always available; unpublishing is not. The vector autoregression,
instrumental variables and the panel estimators name no caller. In the first numbering, `0134` left
the vector autoregression to "a new issue" "if Cyril wants one", and `0135` left IV and panel to a
lot "if Cyril wants either". Cyril opened each: #786, which rests on `0134`'s finding that the model
could be written, and #1155 and #1156, which cite the *no counterpart yet* rows of
[`docs/equivalence.md`](../equivalence.md) and rest on
[#689](https://github.com/CyrilB1531/lodestar/issues/689)'s v1 scope, stated in their bodies as "a
package reaches 1.0.0 when `docs/equivalence.md` carries no *not written* row it means to close".
That scope is the claim on the void of instrumental variables and panel regression, and no
further. Whether another lot may claim a void the same way is not decided here.

A verdict is a decision, not a report. *Written here* means this repository writes it; *delegated*
names the package a reader is sent to; *not written* means it is not to be written until the
reopening condition its row or the consequences name holds.

| capability | verdict | why | from |
| --- | --- | --- | --- |
| `tokenizer.json` and `spiece.model` loading | written here | no .NET tokenizer reads the artefact a user has: every `Microsoft.ML.Tokenizers` 2.0.0 factory takes a vocabulary file, a `spiece.model` or constructed objects | `0068` |
| the encode kernels behind that loader | written here, and held to the incumbent's speed | ordinary code losing to an available alternative is a defect to fix, not a reason to delegate the loader with it | `0068` |
| sparse truncated SVD and NMF over a `CsrMatrix` | written here | Math.NET's QR and SVD are dense and its sparse-SVD request has been open since 2013; parity is provable because Ω is an input rather than a seed | `0059`, `0072` |
| a seed for that draw | not written; Ω stays an input, until a caller asks for `random_state` on the decomposition | reproducing the draw buys parity the explicit Ω already gives, and a caller who holds Ω must not need a seed to use it; the generator such a caller needs is the one below, which moves to `src/Shared/` when a second package draws from it | `0072`, #1157, 2026-09-25 |
| numpy's legacy generator, for the splitters | written here, internal to the package that draws from it | `train_test_split(stratify=y)` breaks ties between classes with `rng.choice` inside `_approximate_mode`, so no permutation a caller hands in replays the reference's split. Two .NET packages reproduce `numpy.random.RandomState` — NumSharp 0.70.0 (`net8.0` and `net10.0` only) and NumpyDotNet 0.9.87.2 (`netstandard2.0`, BSD), read on 2026-09-25 — and a core package carries neither ([decision 0003](0003-the-package-layout-tiers-boundaries-and-edges.md)) | #1157, 2026-09-25 |
| dense PCA projection | delegated to `Microsoft.ML` on every target, NumFlat on `net8.0` and above | ML.NET projects from a `netstandard2.0` package and consumes a sparse vector in O(nnz); centring a `CsrMatrix` densifies, so this repository refuses PCA over sparse input by name | `0059`, `0116` |
| the variance a component explains | written here | ML.NET's PCA exports fourteen members and no eigenvalue; the free `netstandard2.0` incumbent that does report it, Meta.Numerics under MS-PL, has never been held to the scikit-learn corpus this type is held to | `0116`, as amended by `0129` |
| the ten hypothesis-test families | written here | Meta.Numerics carries eight of them on `netstandard2.0` under MS-PL, so the gap is not existence: it is agreement with scipy at `1e-9` through a frozen corpus, and a span API under Apache-2.0 | `0129` |
| the generalized linear model and its table | written here | Accord ships the whole thing under LGPL-2.1 and archived; ML.NET is binary logistic only, with no link function as a concept and its standard errors behind a native MKL dependency; `cs-glm` installs nothing | `0104` |
| HC0–HC3 robust covariances | written here, before the rest of the tail | the package sells the inference table, and a standard error computed under an assumption nobody checked is wrong and silent, where a missing family stops a fit visibly | `0115` |
| WLS, GLS, negative binomial, Gamma | written here, in that order, each opening when the one before ships | they are the same table under a different variance assumption | `0115` |
| inverse Gaussian and Tweedie | not written, until a caller | the same table again, and no caller has asked for either | `0115` |
| the multinomial logit | written here | Accord's is the one incumbent and is LGPL-2.1; `statsmodels`' analytic Newton reproduces itself to `2.1e-15`, so the corpus holds | `0136` |
| the ordered model | not written, void recorded | nothing in .NET fits one, and the reference defines neither score nor Hessian: its default stops `2e-4` short and even Newton moves `1.6e-8` when refitted from its own optimum | `0136` |
| regularised fits — lasso, ridge, elastic net | delegated to `Microsoft.ML`'s LBFGS trainers, with the penalty scaled by the row count | first-party, MIT, and it reaches the same optimum and the same selected variables; the reference publishes no inference table for a penalised fit, deliberately, so there is no apparatus left to add | `0137` |
| mixed and hierarchical models | not written, void recorded | no .NET package fits one, free or commercial, and the reference's five solvers disagree by `1e-5` on a coefficient and `3e-3` on the likelihood when a variance sits on its boundary | `0130` |
| time-series forecasting, seasonality and anomaly detection | delegated to `Microsoft.ML.TimeSeries` | first-party, MIT, maintained, 2.85 M downloads; writing an SSA forecaster beside it is the rewrite this project exists not to do | `0105` |
| the time-series diagnostics — ACF, PACF, Ljung-Box, ADF, KPSS, seasonal decomposition | written here, in `Lodestar.Stats.TimeSeries` | free and permissive, a partial autocorrelation, a stationarity test and a seasonal decomposition exist only in the unadopted `Cortex.TimeSeries`; they are their own package because ADF's lag search is an OLS, which `Lodestar.Stats` must not drag in | `0105` as amended by `0129`, `0133` |
| ARIMA, SARIMAX, state-space estimation | not written, void recorded | no free incumbent estimates one — `Cortex.TimeSeries`' ARIMA returns the pure autoregression's coefficients — and the reference's own optimisers part by `2.6e-4`, one of them reporting non-convergence | `0134` |
| vector autoregression | written here, in `Lodestar.Stats.TimeSeries`, decided 2026-11-19 | `VAR(...).fit(p)` is equation-by-equation least squares on stacked lags and matches `numpy.linalg.lstsq` at `0.0`; no .NET package estimates one. The one of the four time-series models `0134` read — ARIMA, SARIMAX and state space above, and this one — that can be held to a corpus, which is the finding #786 rests on | `0134`, #1219 |
| instrumental variables — 2SLS, LIML, two-step GMM | written here, in `Lodestar.Stats.Regression`, decided 2026-11-19 | seven .NET libraries, three commercial, export nothing that fits one; `linearmodels` 7.0 reproduces each closed form at `1e-15`; claimed under #689's scope by #1155. Iterated GMM is not written, void recorded: it moves with its tolerance at `6.6e-6` | `0135`, #1219 |
| panel estimators — `PanelOLS`, `BetweenOLS`, `FirstDifferenceOLS`, `RandomEffects` | written here, in `Lodestar.Stats.Regression`, decided 2026-11-19 | the same reading, claimed under #689's scope by #1156; the small-sample factors are `linearmodels`' own and a corpus pins them rather than assuming `statsmodels`' | `0135`, #1219 |
| k-means | written here | ahead of both free incumbents on the machine below, and the only other free `netstandard2.0` k-means takes no seed and no starting centres | `0131` |
| DBSCAN | written here | the one free .NET DBSCAN is planar: its `Point` carries `X` and `Y` and nothing else | `0131` |
| agglomerative clustering | written here, with `Aglomera` as its measured incumbent | `Aglomera` covers every linkage on `netstandard2.0` and has had no release since 2020 — the "no *maintained* equivalent" this project writes against — and has never been compared with scikit-learn | `0131` |
| HDBSCAN | delegated to `HdbscanSharp` | MIT, `netstandard2.0`, released 2025 | `0131` |
| Gaussian mixture and k-medoids | delegated to NumFlat on `net8.0`; the mixture is a scoped gap below it | NumFlat covers both where most callers are, and k-medoids is not in scikit-learn at all | `0131` |
| `MiniBatchKMeans` | not written, until a caller | its batches are drawn inside the fit from `random_state` and no parameter hands them in, so a corpus can hold a port only through numpy's legacy generator replayed draw for draw, the one above | `0131` |
| spectral clustering | not written until an eigensolver exists | it needs the leading eigenvectors of an affinity Laplacian, which is not the small dense Gram matrix the explained variance solves | `0131` |
| `KFold`, `StratifiedKFold`, `train_test_split` | written here, first of the preprocessing lots | no .NET splitter reproduces scikit-learn's folds, the maintained first-party one cannot stratify at all, and `Lodestar.Conformal`'s guarantee is a property of how the split was made | `0132` |
| scalers, encoders and the imputer | written here | ML.NET has all of them and welds each to an `IDataView` and a column name; what is added is the same answer on an array, at the reference's category order and unknown-value handling | `0132` |
| SMOTE and imbalanced resampling | not written, void recorded | the emptiest square on the board and the least provable: the one NuGet hit wraps a framework abandoned in 2019, and no parameter hands in the draws | `0132` |
| the kNN dot kernel | written here | ahead of `TensorPrimitives` by 3–7× on one named machine and behind it by at most 23% on another, and the dot is 23–49% of a query on the two; delegation is off the table until a machine shows it ahead by more than this one shows it behind | `0060` as amended by `0140` |
| MinHash, SimHash and a banded LSH index | written here, in `Lodestar.Text.Similarity`, with `MinHashSharp`, `SimhashLib` and LuceneSharp's `MinHashFilter` named as incumbents | the sketch, the banded index and the threshold-to-(b, r) solve all ship in those three, so `0074` first kept the lot closed; what none serves is the solve published rather than hidden in a constructor — a threshold selects a banding only given how much a caller minds a false positive against a false negative — and parity with `datasketch` over permutation coefficients that are an input, not a seed | `0059`, `0074`, #602, 2026-09-10 |
| BM25 over an in-memory `CsrMatrix` | written here | the Block-Max WAND top-k the lot was proposed for ships in `LuceneSharp.Core`; what does not ship is BM25 with no `Directory`, no `IndexWriter`, no codec and no NLP dependency | `0074` |
| keyword extraction — RAKE, TextRank, MMR | written here | a C# YAKE exists and is not written; a search for `rake textrank` returns zero packages | `0059`, `0074` |
| BK-tree | written here; VP-tree kNN delegated to `vptree` | `vptree` is generic over any metric and takes our distance kernels, and a search for `bktree` returns nothing that contains one | `0074` |

**numpy's legacy generator is replayed exactly as far as `check_random_state` reaches** (#1157):
MT19937 seeded by `init_genrand`, bounded integers by masked rejection, Fisher-Yates from the top
for `shuffle` and `permutation`, and `choice(replace=False)` as `permutation(n)[:size]`. A seed is a
`long` in `[0, 2³² − 1]`, numpy's range, so no generator type is published and nothing goes to
`Lodestar.Abstractions`. A second package that draws moves the generator to `src/Shared/`. The
inputs that replaced a seed stay — the `order` permutation `KFold`, `StratifiedKFold` and
`TrainTest` take beside it, and the Ω of the sparse decomposition — because a caller who holds one
must not need a seed to use it. Parity
extends to the seed only where the reference's draw is replayed call for call: a reference that
draws from `np.random.default_rng`, from Python's `random`, or from a generator outside numpy is not
covered.

Three options lost for that row: depending on NumSharp or NumpyDotNet, which a core package may not
do; keeping the seed out and taking only a permutation, which cannot replay a stratified split; and
publishing a generator type, which a seed passed as a number makes unnecessary.

Two options lost for the vector autoregression, instrumental variables and panel rows, decided on
2026-11-19 on the readings `0134` and `0135` took on 2026-09-15, whose absence of a .NET incumbent
was not read again. Keeping them *not written* loses to the issues that opened them. Withdrawing the
three loses: the vector autoregression is released, in `Lodestar.Stats.TimeSeries` 0.1.0, and taking
a release back is what the caller question warns against: "Publishing later is always available;
unpublishing is not." Instrumental variables and the panel estimators were not yet released on
2026-11-19, so the caller rule points toward withdrawing them. They are kept because #1155 and #1156
were opened to close their *no counterpart yet* rows of `docs/equivalence.md` under #689's v1 scope,
and merged; that scope is their claim on the void, and no further.

## Where each measurement holds

A ratio belongs to the machine and the window it was taken in, and to nothing else.

- **The kNN kernel, twice, in opposite directions.** On a hosted runner — 4 cores, AVX2, .NET
  10.0.11, three rounds of nine interleaved runs — `TensorPrimitives` was **1.09–1.23× ahead** on
  the dot and the dot was 49% of a query. On an **AMD Ryzen 7 8700G (AVX-512), Ubuntu 26.04.1, .NET
  10.0.12, pinned to one core**, five runs of nine, our kernel was **3–7× ahead** (dot ratio 0.14
  with the 512-bit path on, 0.32 with it off) and the dot was 23–33% of a query. Neither machine is
  declared the true one; both readings are why the kernel is written here.
- **Clustering, one machine.** AMD Ryzen 7 8700G, default job: Lloyd's iterations from the same
  centres **1.52–3.66× ahead** of NumFlat's, and a whole default fit **5.5–13× cheaper** than
  NumFlat's and **4.1–20× cheaper** than Meta.Numerics'. Every pair agreed on the centres before it
  was timed.
- **The tokenizers, no machine.** `Microsoft.ML.Tokenizers` encoded the same artefacts in 54.33 ms
  against our 112.36 for WordPiece and 56.94 against 682.64 for SentencePiece, both sides returning
  identical ids. Those are **container timings and carry no machine, so the ratios are not
  published as speeds**; the allocation beside them — 3.55 MB against 118.84, 3.09 MB against
  519.51 — is a property of the code path and does not need one.
- **Agreement, which needs no machine.** Over the same Ω, a step-by-step reimplementation of
  `randomized_svd` reproduces `U`, `s` and `Vᵀ` at **exactly 0.0**. ML.NET's LBFGS trainers reach
  `statsmodels`' regularised optimum with the same zeros, `1.8e-5` apart because their weights are
  `float`. The two-sided normal p-value is `ChiSquaredSf(z², 1)` exactly, agreeing with scipy at
  `1.8e-16` at z = 0.5 and `1.1e-13` at z = 37. `RandomState(42).permutation(10)` is
  `[8 1 5 0 7 2 9 4 3 6]` from numpy 2, NumSharp and NumpyDotNet alike.

## Consequences

- **A delegation is a promise to keep reading.** If `Microsoft.ML.TimeSeries` grows an ACF, the
  diagnostics' scope shrinks and this record is superseded rather than edited. That is the cost of delegating to
  something alive, and it is cheaper than duplicating it.
- **An absence claim is the fragile half of every row above.** It is corrected where it is
  published — [`docs/migration/`](../migration/README.md), `README.md`'s incumbent table, a guide —
  and not only here, because a reader meets those before any decision record. The two .NET copies
  of numpy's generator are named where the seed is documented.
- **A commercial incumbent is named, never delegated to.** A migration row recommends what a reader
  can install without buying a licence; `Numerics.NET`, `Dew.Stats`, ILNumerics and NMath are named
  beside the subjects they cover so that an absence claim is not quietly true only of free
  software. Nothing is timed or fitted under a trial licence.
- **Every *not written* row carries its reopening condition**, and it is a caller rather than a
  gap: the ordered model, mixed models, SMOTE, ARIMA, iterated GMM, `MiniBatchKMeans`, a seed for Ω,
  inverse Gaussian and Tweedie each name what the lot would be, and the families whose reference is
  unpinnable also name the conformance question their caller inherits. Spectral clustering is the
  exception: its condition is an eigensolver.
- **A generator one bit wrong fails by name.** A corpus of numpy's raw 32-bit outputs, permutations
  and choices over seeds from 0 to 2³² − 1 is replayed before any splitter is, so the quiet failure
  of a wrong Mersenne Twister surfaces there and not three calls later as a fold that differs.
- **A verdict of *delegated* moves a row in [`docs/equivalence.md`](../equivalence.md) and in
  `docs/migration/`, in the same commit as the reading.** That is where a reader meets it.
