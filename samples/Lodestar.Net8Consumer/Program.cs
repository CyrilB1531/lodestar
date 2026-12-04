using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Lodestar.Net8Consumer;

// Every package a net8.0 or net9.0 app receives as a netstandard build: each must resolve to
// that build, load every assembly it references, and answer one call correctly (#1881).
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
bool passed = true;

// Which build ran, and on which runtime: a local roll-forward can put either on a newer one.
Console.WriteLine($"{FrameworkOf(typeof(PackageCalls).Assembly)} on {RuntimeInformation.FrameworkDescription}");

// A net8.0 build appearing in a package would turn this into a test of nothing. The csproj
// references every package under src/, and this count matches it: check_readme_pack_loop.py asserts both.
List<Assembly> builds = [.. References.Deployed()];
passed &= Report("Lodestar packages deployed", builds.Count.ToString(CultureInfo.InvariantCulture), "18");
foreach (Assembly build in builds)
{
    passed &= Report(build.GetName().Name!, FrameworkOf(build), References.ExpectedFramework(build));
}

// Before any call: a missing reference would otherwise surface only on the path that binds it.
foreach (string unresolved in References.Unresolved(builds))
{
    passed &= Report("reference", unresolved, "loaded");
}

if (!passed)
{
    Console.WriteLine("FAILED");
    return 1;
}

foreach ((string package, double actual, double expected) in PackageCalls.Answers())
{
    passed &= Report(package, actual.ToString("R", CultureInfo.InvariantCulture), expected.ToString("R", CultureInfo.InvariantCulture));
}

// The model's table is four wide; the hybrid search fuses c (keyword) and a (vector), then b alone.
int dimensions = await InteropCalls.EmbedAsync().ConfigureAwait(false);
passed &= Report("Lodestar.Extensions.AI", dimensions.ToString(CultureInfo.InvariantCulture), "4");
passed &= Report("Lodestar.Extensions.VectorData", await InteropCalls.SearchAsync().ConfigureAwait(false), "c,a,b");

Console.WriteLine(passed ? "OK" : "FAILED");
return passed ? 0 : 1;

static string FrameworkOf(Assembly assembly) =>
    assembly.GetCustomAttributes(typeof(TargetFrameworkAttribute), false)
        .OfType<TargetFrameworkAttribute>().Single().FrameworkName;

static bool Report(string subject, string actual, string expected)
{
    bool same = actual == expected;
    Console.WriteLine($"{(same ? "ok  " : "FAIL")} {subject}: {actual}{(same ? string.Empty : $", expected {expected}")}");
    return same;
}
