using System.Reflection;

namespace Lodestar.Net8Consumer;

/// <summary>
/// Every assembly a Lodestar build references, loaded up front. The runtime binds a reference
/// only when code using it first runs, so a call that misses it proves nothing: Levenshtein
/// never touches System.Text.Json, which Lodestar.Text references (#1881).
/// </summary>
internal static class References
{
    private const string Lodestar = "Lodestar.";

    /// <summary>
    /// Each reference that failed to load, as "referencing assembly -> missing one: why", walking
    /// from <paramref name="roots"/> into every assembly reached that is deployed beside this app:
    /// the Lodestar ones and the third-party ones they bring, such as
    /// Microsoft.Extensions.VectorData.Abstractions, whose own references fail the same way. The
    /// shared framework's assemblies are not walked: the runtime ships them whole.
    /// </summary>
    public static IEnumerable<string> Unresolved(IEnumerable<Assembly> roots)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var pending = new Queue<Assembly>(roots);
        while (pending.Count > 0)
        {
            Assembly assembly = pending.Dequeue();
            if (!seen.Add(assembly.FullName!))
            {
                continue;
            }

            foreach (AssemblyName reference in assembly.GetReferencedAssemblies())
            {
                Assembly? loaded = TryLoad(reference, out string? failure);
                if (loaded is null)
                {
                    yield return $"{assembly.GetName().Name} -> {reference.FullName}: {failure}";
                }
                else if (IsDeployed(loaded))
                {
                    pending.Enqueue(loaded);
                }
            }
        }
    }

    /// <summary>
    /// Every Lodestar assembly deployed beside this app, itself apart, loaded by name rather than
    /// through a type: a type whose members name a missing assembly fails to load, and would
    /// stop the run before it could say which one is missing.
    /// </summary>
    public static IEnumerable<Assembly> Deployed()
    {
        string self = typeof(References).Assembly.GetName().Name!;
        return Directory.EnumerateFiles(AppContext.BaseDirectory, Lodestar + "*.dll")
            .Select(Path.GetFileNameWithoutExtension)
            .OfType<string>()
            .Where(name => name != self)
            .Order(StringComparer.Ordinal)
            .Select(name => Assembly.Load(new AssemblyName(name)));
    }

    /// <summary>The build a net8.0 or net9.0 app must receive: ILGPU publishes no netstandard2.0 asset.</summary>
    public static string ExpectedFramework(Assembly assembly) =>
        assembly.GetName().Name == "Lodestar.Gpu" ? ".NETStandard,Version=v2.1" : ".NETStandard,Version=v2.0";

    private static Assembly? TryLoad(AssemblyName reference, out string? failure)
    {
        try
        {
            failure = null;
            return Assembly.Load(reference);
        }
        catch (FileNotFoundException exception)
        {
            failure = exception.GetType().Name;
        }
        catch (FileLoadException exception)
        {
            failure = $"{exception.GetType().Name}: {exception.Message}";
        }
        catch (BadImageFormatException exception)
        {
            failure = exception.GetType().Name;
        }

        return null;
    }

    // Case-insensitive where the file system usually is, so a path spelled otherwise still counts.
    private static bool IsDeployed(Assembly assembly) =>
        string.Equals(
            Path.GetDirectoryName(Path.GetFullPath(assembly.Location)),
            Path.TrimEndingDirectorySeparator(Path.GetFullPath(AppContext.BaseDirectory)),
            OperatingSystem.IsLinux() ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase);
}
