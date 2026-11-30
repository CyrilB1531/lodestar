# TTest

Student's and Welch's *t*-tests: independent, paired and one-sample.

Arrays in, a statistic and a p-value out; every entry point is static.
[`Independent`](ttest-independent.md) defaults to [`Variance.Welch`](variance.md), where
`scipy.stats.ttest_ind` defaults to Student's `equal_var=True` — pooling is only correct when
the two populations really share a variance, so the safer default costs a word at the call site
rather than a wrong answer. Each p-value is Student's tail at the numerator over its standard error,
that quotient held past a double, since the tail amplifies its rounding about `(df + 1)·t²/(df + t²)`-fold
([#1854](https://github.com/CyrilB1531/lodestar/issues/1854)).

## Members

| Member | What it does |
| --- | --- |
| [`TTest.Independent`](ttest-independent.md) | Compares the means of two independent samples. |
| [`TTest.Paired`](ttest-paired.md) | The paired *t*-test: a one-sample test on the differences. |
| [`TTest.OneSample`](ttest-onesample.md) | Compares a sample's mean against a stated population mean. |
