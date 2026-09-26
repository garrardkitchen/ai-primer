#!/usr/bin/env -S dotnet --
// dep-age.cs: a .NET 10 file-based app (no .csproj needed).
//
// Finds NuGet, PyPI and npm dependencies, looks up the latest stable version of each,
// and classifies how far behind they are:
//   🔴 High   = a major version behind (likely breaking changes)
//   🟠 Medium = a minor version behind
//   🟡 Low    = a patch version behind
//
//   dotnet run --file dep-age.cs -- --path ./src
//   dotnet run --file dep-age.cs -- --format json --fail-on high
//
// Exit codes: 0 = success, 2 = invalid arguments, 3 = findings at or above --fail-on.

using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Xml.Linq;

const string Usage = """
    Usage: dep-age [--path <dir>] [--format markdown|json] [--fail-on none|low|medium|high]

      --path <dir>      Folder to scan recursively (default: current folder)
      --format <fmt>    markdown (default) or json
      --fail-on <lvl>   Exit with code 3 if any finding is at or above this level (default: none)
      --help            Show this help

    Scans: *.csproj, *.fsproj, Directory.Packages.props, '#:package' lines in *.cs,
           requirements*.txt and package.json
    """;

// ---- 1. Parse arguments -------------------------------------------------------
var root = ".";
var format = "markdown";
var failOn = "none";

for (var i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--help" or "-h":
            Console.WriteLine(Usage);
            return 0;
        case "--path" when i + 1 < args.Length:
            root = args[++i];
            break;
        case "--format" when i + 1 < args.Length && args[i + 1] is "markdown" or "json":
            format = args[++i];
            break;
        case "--fail-on" when i + 1 < args.Length && args[i + 1] is "none" or "low" or "medium" or "high":
            failOn = args[++i];
            break;
        default:
            Console.Error.WriteLine($"error: unknown or incomplete argument '{args[i]}'");
            Console.Error.WriteLine(Usage);
            return 2;
    }
}

if (!Directory.Exists(root))
{
    Console.Error.WriteLine($"error: folder not found: {root}");
    return 2;
}

// ---- 2. Find dependencies -------------------------------------------------------
var found = Scanner.Scan(root);

// ---- 3. Look up latest versions (8 at a time) ------------------------------------------
using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
http.DefaultRequestHeaders.UserAgent.ParseAdd("ai-primer-dep-age/1.0");

var latest = new ConcurrentDictionary<(string Eco, string Name), Lookup>();
var unique = found.Select(d => (d.Ecosystem, d.Name)).Distinct().ToList();
await Parallel.ForEachAsync(unique, new ParallelOptions { MaxDegreeOfParallelism = 8 }, async (key, ct) =>
    latest[key] = await Registry.LatestAsync(http, key.Ecosystem, key.Name, ct));

// ---- 4. Classify ----------------------------------------------------------------------
var outdated = new List<Finding>();
var unknown = new List<Unknown>();
var current = 0;

// Group identical name+version pairs so each appears once with every file it was found in.
foreach (var group in found.GroupBy(d => (d.Ecosystem, Name: d.Name.ToLowerInvariant(), d.Version)))
{
    var first = group.First();
    var lookup = latest[(first.Ecosystem, first.Name)];
    var files = group.Select(d => d.File).Distinct().OrderBy(f => f, StringComparer.Ordinal).ToList();

    if (lookup.Version is null)
    {
        unknown.Add(new Unknown(first.Name, first.Ecosystem, lookup.Error!));
        continue;
    }

    var behind = SemVer.Behind(first.Version, lookup.Version);
    if (behind is null) { current++; continue; }

    var priority = behind switch { "major" => "high", "minor" => "medium", _ => "low" };
    outdated.Add(new Finding(priority, first.Name, first.Ecosystem, first.Version, lookup.Version, behind, files));
}

outdated = outdated
    .OrderBy(f => Rank(f.Priority))
    .ThenBy(f => f.Name.ToLowerInvariant(), StringComparer.Ordinal)
    .ThenBy(f => f.Current, StringComparer.Ordinal)
    .ToList();
unknown = unknown.OrderBy(u => u.Name.ToLowerInvariant(), StringComparer.Ordinal).ToList();

var summary = new Summary(
    outdated.Count(f => f.Priority == "high"),
    outdated.Count(f => f.Priority == "medium"),
    outdated.Count(f => f.Priority == "low"),
    current,
    unknown.Count);
var scanned = outdated.Count + current + unknown.Count;

// ---- 5. Write the output ------------------------------------------------------------------
if (format == "json")
{
    // File-based apps default to PublishAot=true, which disables reflection-based JSON.
    // The source-generated AppJson context below keeps this AOT-safe.
    var report = new Report(root, scanned, summary, outdated, unknown);
    Console.WriteLine(JsonSerializer.Serialize(report, AppJson.Default.Report));
}
else
{
    var md = new StringBuilder();
    md.AppendLine("# Dependency age report");
    md.AppendLine();
    md.AppendLine($"_Scanned {scanned} package(s) in `{root}` on {DateTime.UtcNow:yyyy-MM-dd}: " +
                  $"🔴 {summary.High} high, 🟠 {summary.Medium} medium, 🟡 {summary.Low} low, ✅ {summary.Current} current._");

    if (outdated.Count > 0)
    {
        md.AppendLine();
        md.AppendLine("| Priority | Package | Ecosystem | Current | Latest | Behind | Found in |");
        md.AppendLine("|---|---|---|---|---|---|---|");
        foreach (var f in outdated)
            md.AppendLine($"| {Label(f.Priority)} | {f.Name} | {f.Ecosystem} | {f.Current} | {f.Latest} | {f.Behind} | {string.Join(", ", f.FoundIn)} |");
    }

    if (unknown.Count > 0)
    {
        md.AppendLine();
        md.AppendLine("## ⚠️ Could not check");
        md.AppendLine();
        foreach (var u in unknown) md.AppendLine($"- `{u.Name}` ({u.Ecosystem}): {u.Reason}");
    }

    Console.Write(md.ToString());
}

if (failOn == "none") return 0;
return outdated.Any(f => Rank(f.Priority) <= Rank(failOn)) ? 3 : 0;

static int Rank(string priority) => priority switch { "high" => 0, "medium" => 1, _ => 2 };
static string Label(string priority) => priority switch { "high" => "🔴 High", "medium" => "🟠 Medium", _ => "🟡 Low" };

// ---- Types (must come after top-level statements) --------------------------------------------

record Dependency(string Ecosystem, string Name, string Version, string File);
record Lookup(string? Version, string? Error);
record Finding(string Priority, string Name, string Ecosystem, string Current, string Latest, string Behind, List<string> FoundIn);
record Unknown(string Name, string Ecosystem, string Reason);
record Summary(int High, int Medium, int Low, int Current, int Unknown);
record Report(string Path, int Scanned, Summary Summary, List<Finding> Outdated, List<Unknown> Unknown);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, WriteIndented = true)]
[JsonSerializable(typeof(Report))]
partial class AppJson : JsonSerializerContext;

static class Scanner
{
    static readonly HashSet<string> SkipDirs = [".git", "bin", "obj", "node_modules", ".venv", "venv", "__pycache__", "artifacts"];
    static readonly Regex FileBasedPackage = new(@"^#:package\s+([^@\s]+)@(\S+)");
    static readonly Regex Requirement = new(@"^\s*([A-Za-z0-9_.\-]+)(\[[^\]]*\])?\s*==\s*([0-9][^\s;#]*)");
    static readonly Regex NpmVersion = new(@"^[\^~>=v\s]*(\d+(\.\d+){0,2})");

    public static List<Dependency> Scan(string root)
    {
        var results = new List<Dependency>();
        foreach (var path in Walk(root))
        {
            var name = Path.GetFileName(path);
            var rel = Path.GetRelativePath(root, path).Replace('\\', '/');

            if (name.EndsWith(".csproj") || name.EndsWith(".fsproj") || name == "Directory.Packages.props")
                results.AddRange(FromMsBuild(path, rel));
            else if (name.EndsWith(".cs"))
                results.AddRange(FromFileBasedApp(path, rel));
            else if (name.StartsWith("requirements") && name.EndsWith(".txt"))
                results.AddRange(FromRequirements(path, rel));
            else if (name == "package.json")
                results.AddRange(FromPackageJson(path, rel));
        }
        return results;
    }

    static IEnumerable<string> Walk(string dir)
    {
        foreach (var file in Directory.GetFiles(dir).OrderBy(f => f, StringComparer.Ordinal))
            yield return file;
        foreach (var sub in Directory.GetDirectories(dir).OrderBy(d => d, StringComparer.Ordinal))
            if (!SkipDirs.Contains(Path.GetFileName(sub)))
                foreach (var file in Walk(sub)) yield return file;
    }

    static IEnumerable<Dependency> FromMsBuild(string path, string rel)
    {
        XDocument doc;
        try { doc = XDocument.Load(path); } catch { yield break; }

        foreach (var e in doc.Descendants().Where(e => e.Name.LocalName is "PackageReference" or "PackageVersion"))
        {
            var id = (string?)e.Attribute("Include") ?? (string?)e.Attribute("Update");
            var version = (string?)e.Attribute("Version") ?? e.Elements().FirstOrDefault(c => c.Name.LocalName == "Version")?.Value;
            // Skip MSBuild variables, ranges and wildcards; they can't be compared reliably.
            if (id is null || string.IsNullOrWhiteSpace(version) || version.IndexOfAny(['$', '[', '(', '*']) >= 0) continue;
            yield return new Dependency("nuget", id, version.Trim(), rel);
        }
    }

    static IEnumerable<Dependency> FromFileBasedApp(string path, string rel)
    {
        // Directives must sit at the top of the file, so stop at the first code line.
        foreach (var line in File.ReadLines(path))
        {
            if (line.StartsWith("#!") || line.StartsWith("//") || line.StartsWith("#:property") || line.StartsWith("#:sdk") || string.IsNullOrWhiteSpace(line)) continue;
            var m = FileBasedPackage.Match(line);
            if (!m.Success) { if (!line.StartsWith("#:")) yield break; continue; }
            if (!m.Groups[2].Value.Contains('*')) yield return new Dependency("nuget", m.Groups[1].Value, m.Groups[2].Value, rel);
        }
    }

    static IEnumerable<Dependency> FromRequirements(string path, string rel)
    {
        foreach (var line in File.ReadLines(path))
        {
            var m = Requirement.Match(line);
            if (m.Success) yield return new Dependency("pypi", m.Groups[1].Value, m.Groups[3].Value, rel);
        }
    }

    static IEnumerable<Dependency> FromPackageJson(string path, string rel)
    {
        JsonDocument doc;
        try { doc = JsonDocument.Parse(File.ReadAllText(path)); } catch { yield break; }
        using (doc)
        {
            foreach (var section in new[] { "dependencies", "devDependencies" })
            {
                if (!doc.RootElement.TryGetProperty(section, out var deps) || deps.ValueKind != JsonValueKind.Object) continue;
                foreach (var dep in deps.EnumerateObject())
                {
                    var m = NpmVersion.Match(dep.Value.GetString() ?? "");
                    if (m.Success) yield return new Dependency("npm", dep.Name, m.Groups[1].Value, rel);
                }
            }
        }
    }
}

static class Registry
{
    public static async Task<Lookup> LatestAsync(HttpClient http, string ecosystem, string name, CancellationToken ct)
    {
        var url = ecosystem switch
        {
            "nuget" => $"https://api.nuget.org/v3-flatcontainer/{name.ToLowerInvariant()}/index.json",
            "pypi" => $"https://pypi.org/pypi/{name}/json",
            _ => $"https://registry.npmjs.org/{name.Replace("/", "%2F")}/latest",
        };

        try
        {
            using var response = await http.GetAsync(url, ct);
            if ((int)response.StatusCode == 404) return new Lookup(null, "not found in registry");
            if (!response.IsSuccessStatusCode) return new Lookup(null, $"registry returned HTTP {(int)response.StatusCode}");

            // JsonDocument reads JSON without reflection, so it is AOT-safe too.
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
            string? version = ecosystem switch
            {
                // NuGet lists versions oldest-first and includes prereleases (they contain '-').
                "nuget" => doc.RootElement.GetProperty("versions").EnumerateArray()
                    .Select(v => v.GetString()!).LastOrDefault(v => !v.Contains('-')),
                "pypi" => doc.RootElement.GetProperty("info").GetProperty("version").GetString(),
                _ => doc.RootElement.GetProperty("version").GetString(),
            };
            return version is null ? new Lookup(null, "no stable version found") : new Lookup(version, null);
        }
        catch (Exception)
        {
            return new Lookup(null, "lookup failed (network error or timeout)");
        }
    }
}

static class SemVer
{
    static readonly Regex Parts = new(@"^v?(\d+)(?:\.(\d+))?(?:\.(\d+))?");

    /// Returns "major", "minor", "patch", or null when current is up to date (or newer).
    public static string? Behind(string current, string latest)
    {
        var (c, l) = (Parse(current), Parse(latest));
        if (c is null || l is null) return null;
        if (l.Value.Major != c.Value.Major) return l.Value.Major > c.Value.Major ? "major" : null;
        if (l.Value.Minor != c.Value.Minor) return l.Value.Minor > c.Value.Minor ? "minor" : null;
        return l.Value.Patch > c.Value.Patch ? "patch" : null;
    }

    static (int Major, int Minor, int Patch)? Parse(string version)
    {
        var m = Parts.Match(version);
        if (!m.Success) return null;
        int Part(int i) => m.Groups[i].Success ? int.Parse(m.Groups[i].Value) : 0;
        return (Part(1), Part(2), Part(3));
    }
}
