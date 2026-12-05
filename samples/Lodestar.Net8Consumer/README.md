# Lodestar.Net8Consumer

A console application, built for `net8.0` and `net9.0`, that references all eighteen packages by
`PackageReference`, from the packages this working tree just packed into `./artifacts`
(`samples/NuGet.config` maps `Lodestar.*` there). A `net8.0` or `net9.0` app receives their
netstandard builds (`netstandard2.1` for `Lodestar.Gpu`, `netstandard2.0` for the rest) and
resolves those builds' dependency groups against its own framework's assets, which a dependency
can carry apart for the two, and which no other project here does: `Lodestar.Sample` is
`net10.0`, and the netstandard mirrors under `tests/` load the netstandard assemblies through a
`net10.0` restore. That gap let `Lodestar.Extensions.VectorData` ship a build referencing
`Microsoft.Bcl.AsyncInterfaces` with nothing bringing it to such an app
([#1881](https://github.com/CyrilB1531/lodestar/issues/1881)). The name predates the `net9.0`
build.

It prints which build ran on which runtime, then, before any call, checks that all eighteen
packages are deployed, that each resolved to its netstandard build, and that every assembly each
Lodestar build references loads: the runtime binds a reference only when code using it first runs,
so a call alone would miss one. It then makes one call into each package whose answer is known by
hand, embeds two texts through `OnnxEmbeddingGenerator` with the synthetic `tiny_embedder.onnx`,
and runs a hybrid and a vector search over a `LodestarVectorStoreCollection`. It prints a line per
check and `OK`, and exits 0 when every check passes and 1 otherwise, naming the reference that did
not load; an exception a call throws exits non-zero too.

## Run it

Pack the eighteen packages first (the loop is in the root [`README.md`](../../README.md)), then
restore into a fresh package folder, so the run judges this tree's packages rather than a copy an
earlier run extracted. Each build runs on its own runtime, which CI installs. Where that runtime is
missing, `DOTNET_ROLL_FORWARD=Major` runs it on a newer one and keeps its asset resolution, but
proves less: the newer runtime's in-box assemblies carry higher versions, so a reference newer
than the older framework provides resolves there and fails only on the real one.

```bash
(for framework in net8.0 net9.0; do
  NUGET_PACKAGES=$(mktemp -d) DOTNET_ROLL_FORWARD=Major \
    dotnet run -c Release --project samples/Lodestar.Net8Consumer --framework "$framework" || exit 1
done)
```

The subshell fails as soon as one build does: a bare loop would report `net9.0`'s status alone,
and an `exit` outside a subshell would close the shell it was typed into.

It is outside `Lodestar.slnx`, so `dotnet build Lodestar.slnx` does not reach it; CI's
`Sample consumes the packages` job runs it after `Lodestar.Sample`.
