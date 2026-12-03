# Metaphone

Metaphone (Lawrence Philips, 1990): English spelling reduced to the sounds it stands for.

<!-- docs-declaration -->

```csharp
public static class Metaphone
```

**Example** — two silent letters, gone.

```csharp
using Lodestar.Text.Phonetics;

string knight = Metaphone.Encode("Knight");  // => NT
string wright = Metaphone.Encode("Wright");  // => RT
```

**Remarks** — this is the one of the three that **knows how English is spelled**. `Knight` starts
with an `n` sound and `Wright` with an `r`, and Metaphone says so; [`Soundex`](soundex.md) and
[`Nysiis`](nysiis.md) both key on the written first letter and file them under `K` and `W`.

The output alphabet is `B X S K J T F H L M N P R 0 W Y`, where `X` is "sh" and `0` is "th" —
`Thomas` encodes to `0MS` and `Christina` to `XRSTN`. Vowels appear only at the start of a word.
The code is variable length, and on the 130 real words of its corpus it runs from 1 to 6
characters.

Reference behaviour is `jellyfish.metaphone` 1.2.1, on any input: real words, random letter
sequences, punctuation and non-ASCII letters alike, [decision 0005](../../../decisions/0005-the-proof-standard-and-the-oracle-each-family-is-frozen-from.md).

**Applies to** — net10.0, netstandard2.0.

**See also** — [`Soundex`](soundex.md), [`Nysiis`](nysiis.md),
[the phonetics index](../phonetics.md).

## Members

| Member | What it does |
| --- | --- |
| [`Metaphone.Encode`](metaphone-encode.md) | The Metaphone code of one word. |
