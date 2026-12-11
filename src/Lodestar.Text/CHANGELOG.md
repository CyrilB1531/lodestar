# Changelog — Lodestar.Text

What changed in `Lodestar.Text`, one release at a time and newest first. Each entry is one
sentence, the issue and the commit, as [`CONTRIBUTING.md`](https://github.com/CyrilB1531/lodestar/blob/main/CONTRIBUTING.md#definition-of-done)'s item 7 sets out.

Everything before 1.0.0 is in [this file as it stood before the release](https://github.com/CyrilB1531/lodestar/blob/cf480848/src/Lodestar.Text/CHANGELOG.md), the [release tags](https://github.com/CyrilB1531/lodestar/tags) and the [closed issues](https://github.com/CyrilB1531/lodestar/issues?q=is%3Aissue+is%3Aclosed+label%3ALodestar.Text).

## [Unreleased]

## [1.0.1] — 2026-12-10

### Changed

- `System.Text.Json` moves from 10.0.15 to 10.0.16 on `netstandard2.0`, the first release past [GHSA-jhxf-6qff-p2jg](https://github.com/advisories/GHSA-jhxf-6qff-p2jg). ([#1908](https://github.com/CyrilB1531/lodestar/issues/1908))
- `Osa.Distance` past 64 Latin-1 units runs Hyyrö's blocked bit-parallel recurrence, `Jaro` and `JaroWinkler` find matches in linear time past sixteen units when the second string is Latin-1, `Hamming` compares vectors at a time on .NET 10, `DamerauLevenshtein.Distance` numbers Latin-1 units by a table rather than a dictionary, and the distances' UTF-16 overloads that drop a shared prefix and suffix find them a vector at a time on .NET 10, with the same results. ([#1904](https://github.com/CyrilB1531/lodestar/issues/1904))
- `IndelPattern` sends a pair sharing sixteen units at either end back to the pairwise call on a one-word pattern too on .NET 10, where the vector trim made that call faster than the held scan: at worst 1.21× the pairwise call, against 2.08× unprobed. ([#1904](https://github.com/CyrilB1531/lodestar/issues/1904))

## [1.0.0] — 2026-12-04

### Added

- `PorterStemmer.Stem(word, PorterStemmerMode)` stems by Martin Porter's extensions as well as by the 1980 paper, which `Stem(word)` keeps. ([#1193](https://github.com/CyrilB1531/lodestar/issues/1193))

### Changed

- `System.Text.Json` moves from 10.0.12 to 10.0.15 on `netstandard2.0`. ([#1875](https://github.com/CyrilB1531/lodestar/issues/1875))
- `Metaphone`, `Nysiis`, `Soundex` and `MatchRatingApproach` follow jellyfish on every input, apostrophes, spaces, full uppercase mapping and UTF-8 codex lengths included, and `MatchRatingApproach.Compare` answers `null` for a name the codex refuses. ([#1194](https://github.com/CyrilB1531/lodestar/issues/1194), [#1195](https://github.com/CyrilB1531/lodestar/issues/1195), [#1198](https://github.com/CyrilB1531/lodestar/issues/1198))
- `EnglishSnowballStemmer` and `DanishSnowballStemmer` follow nltk, their stated reference, where they followed Snowball: English R2 after a long rewrite, and Danish undoubling over the whole word. ([#1198](https://github.com/CyrilB1531/lodestar/issues/1198))
- `HashingVectorizer` keeps a bucket whose signs cancel as a stored zero, as scikit-learn does. ([#1198](https://github.com/CyrilB1531/lodestar/issues/1198))
- `CountVectorizerOptions.StripAccents` drops the characters of non-zero combining class rather than every nonspacing mark. ([#1198](https://github.com/CyrilB1531/lodestar/issues/1198))
- `Tversky.Similarity` scores an empty input 0 and a pair with nothing to divide by 0, as textdistance does. ([#1198](https://github.com/CyrilB1531/lodestar/issues/1198))
- `JaroWinkler` refuses a `prefixWeight` outside `[0, 1]` and caps the score at 1, as rapidfuzz does. ([#1198](https://github.com/CyrilB1531/lodestar/issues/1198))
- `LshIndex.Query` returns candidates in insertion order whichever band found them. ([#1198](https://github.com/CyrilB1531/lodestar/issues/1198))
- The vectorizers refuse an undefined `AnalyzerKind` when built rather than at `Save`. ([#1198](https://github.com/CyrilB1531/lodestar/issues/1198))
- `Bm25Index` averages the negative-IDF floor over the terms some document holds, as rank_bm25 does. ([#1198](https://github.com/CyrilB1531/lodestar/issues/1198))
- The token patterns of the vectorizers, `Rake` and `TextRank` are read as Python's `re` reads them: `\w`, `\b`, `\d` and `\s` over code points, marks outside `\w` and every number inside, and `(?u)` accepted. ([#1239](https://github.com/CyrilB1531/lodestar/pull/1239))
- `CountVectorizer` and `TfidfVectorizer` refuse a corpus that yields no term, or none left by `MinDf` and `MaxDf`, as scikit-learn does. ([#1239](https://github.com/CyrilB1531/lodestar/pull/1239))
- `TextRank` ranks over a sparse adjacency, `DamerauLevenshtein` strips the common affixes and keeps three rows, and `BkTree.Nearest` holds its hits in a bounded heap. ([#1199](https://github.com/CyrilB1531/lodestar/issues/1199))
- `CountVectorizer`, `TfidfVectorizer` and `HashingVectorizer` save faster, and allocate less where their artifact passes a mebibyte. ([#1643](https://github.com/CyrilB1531/lodestar/issues/1643), [#1649](https://github.com/CyrilB1531/lodestar/issues/1649))
- A token pattern is read on Python's grammar — surrogates, ranges past U+FFFF, repeats of supplementary characters, `\Z`, `{,n}` and comments as Python reads them — and one Python refuses as .NET reads it. ([#1650](https://github.com/CyrilB1531/lodestar/issues/1650))
- `TfidfVectorizer.Idf` and `TfidfTransformer.Idf` hand out a read-only view of the fitted weights rather than the array itself. ([#1627](https://github.com/CyrilB1531/lodestar/issues/1627))
- `CountVectorizer.GetFeatureNames` and `TfidfVectorizer.GetFeatureNames` hand out a read-only view of the vocabulary rather than the array itself. ([#1670](https://github.com/CyrilB1531/lodestar/issues/1670))
- The `Lodestar.*` dependencies' floor is 1.0.0. ([#1109](https://github.com/CyrilB1531/lodestar/issues/1109))

### Fixed

- `TfidfVectorizer.Save` and `SaveAsync` refuse before writing a byte a non-finite idf weight and idf weights whose base64 block comes within two mebibytes of the most the JSON writer holds in one buffer — from 201,129,984 weights — where the weight was refused, and the block failed to be written or its byte count wrapped, only after the vocabulary had been written. ([#1617](https://github.com/CyrilB1531/lodestar/issues/1617))
- The three vectorizers' saves write their vocabulary and stop words a mebibyte at a time and refuse before their first byte a string beyond what the JSON writer can write, and their loads read an artifact past one array in segments from any stream, where a save held the whole artifact in the writer and failed past about 2 GB, and a load refused what it could not hold in one array. ([#1618](https://github.com/CyrilB1531/lodestar/issues/1618))
- Before .NET 6 — on .NET Framework, .NET Core and .NET 5, and on legacy Mono, held there unmeasured — the bit-parallel distances hand a pattern over to the dynamic program at those runtimes' largest array of elements wider than a byte, `0x7FEFFFFF`, where a table between it and `Array.MaxLength` failed to allocate. ([#1614](https://github.com/CyrilB1531/lodestar/issues/1614))
- `GermanSnowballStemmer` removes `-ung` and the `ig` it uncovers. ([#1190](https://github.com/CyrilB1531/lodestar/issues/1190))
- `PortugueseSnowballStemmer` removes `-em` and `-ávamos`, and drops the trema after `g` and `q` as nltk does. ([#1191](https://github.com/CyrilB1531/lodestar/issues/1191))
- `SpanishSnowballStemmer` searches steps 2a and 2b inside RV, takes nltk's step 2b list, and drops the whole word's accents after a pronoun as nltk does. ([#1192](https://github.com/CyrilB1531/lodestar/issues/1192))
- `PorterStemmer.Stem(word)` applies the 1980 rules it claimed, where it applied Martin's extensions. ([#1193](https://github.com/CyrilB1531/lodestar/issues/1193))
- `ItalianSnowballStemmer` has no bare `-er` in step 2. ([#1198](https://github.com/CyrilB1531/lodestar/issues/1198))
- `HashingVectorizer` honours `CountVectorizerOptions.Binary`. ([#1196](https://github.com/CyrilB1531/lodestar/issues/1196))
- A vectorizer saved with an n-gram range starting below 1 loads back. ([#1197](https://github.com/CyrilB1531/lodestar/issues/1197))
- `Jaccard`, `SorensenDice`, `Overlap`, `Cosine` and `Tversky` take a lone surrogate as one code point at `TextElement.CodePoint` rather than throwing. ([#1261](https://github.com/CyrilB1531/lodestar/issues/1261))
- A token pattern with one capturing group yields the group's text, as `re.findall` does, and one with two or more the whole match, as before. ([#1262](https://github.com/CyrilB1531/lodestar/issues/1262), [#1657](https://github.com/CyrilB1531/lodestar/issues/1657))
- The `char` and `char_wb` analyzers cut n-grams by code point, so an astral character is one character, and a lone surrogate in a term, a stop word or the pattern survives `Save` and `Load`. ([#1263](https://github.com/CyrilB1531/lodestar/issues/1263))
- The vectorizers' vocabulary and `Rake`'s tie-break sort by code point, as Python sorts a `str`. ([#1264](https://github.com/CyrilB1531/lodestar/issues/1264))
- The three vectorizers save the stop words their analyzer filters with, copied when it was built, rather than the caller's collection as it stands at the save. ([#1648](https://github.com/CyrilB1531/lodestar/issues/1648))
- A refused synchronous save of the three vectorizers raises its refusal rather than the exception of a stream whose flush fails. ([#1641](https://github.com/CyrilB1531/lodestar/issues/1641))
- A token pattern over a text holding a surrogate reads `.`, `\S` and a negated class repeated without bound as a loop of units, checks for a match starting inside a pair outside the pattern and, read on Python's grammar, has no match timeout, as Python's has none; a short text is read before the pattern is compiled. ([#1665](https://github.com/CyrilB1531/lodestar/issues/1665), [#1666](https://github.com/CyrilB1531/lodestar/issues/1666))
- A token pattern reads alike whichever thread first meets a text holding a surrogate, where one short of stack kept reading half-pairs. ([#1667](https://github.com/CyrilB1531/lodestar/issues/1667))
- `(?i)` in a token pattern folds case as Python's `re` does, where .NET's folding left `ſ`, `İ` and supplementary letters apart. ([#1668](https://github.com/CyrilB1531/lodestar/issues/1668))
- A `\B` token pattern no longer matches an empty document, as Python's never does. ([#1669](https://github.com/CyrilB1531/lodestar/issues/1669))
- After an empty match, a token pattern tries a non-empty one at the same place, as Python's `re.findall` does, where `|a` over `a` gave the empty token alone. ([#1671](https://github.com/CyrilB1531/lodestar/pull/1671), [`3c3fc415`](https://github.com/CyrilB1531/lodestar/commit/3c3fc415))
- A token pattern whose class or branches, at any level, join `\w` with `\S` or `\W`, or name one set twice, reads a text holding a surrogate in Python's time, where it spelled the 5,000-character word set twice. ([#1672](https://github.com/CyrilB1531/lodestar/issues/1672))
- A token pattern reads short texts holding a surrogate compiled once the interpreter has cost what compiling does, or has run out once, where each such text could pay a second again; one with a lazy repeat with a bound over a group, which .NET's two engines read apart, keeps choosing by the text's length as before. ([#1673](https://github.com/CyrilB1531/lodestar/issues/1673))
- `StopWords.English` and the Snowball lists refuse an edit through a cast on netstandard2.0, as on net10, and so are no longer a `HashSet<string>` there. ([#1674](https://github.com/CyrilB1531/lodestar/issues/1674))
- The vectorizers, `Rake` and `TextRank` of one token pattern share its compiled readings, of text holding a surrogate and of text without, which each new one compiled again, 10 ms for `\w`; the process holds those of fifteen patterns. ([#1677](https://github.com/CyrilB1531/lodestar/issues/1677))
