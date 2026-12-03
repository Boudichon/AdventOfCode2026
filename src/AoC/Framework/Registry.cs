using System.Reflection;

namespace AoC.Framework;

/// <summary>A discovered solution: which day, part and version it is.</summary>
public sealed record SolutionInfo(int Day, int Part, string Version, Type Type)
{
    /// <summary>True for the plain <c>Part1</c>/<c>Part2</c> class (the baseline).</summary>
    public bool IsOriginal => Version.Length == 0;

    public string ClassName => Type.Name;

    /// <summary>"original", "v2", "Fast"...</summary>
    public string VersionLabel => IsOriginal ? "original" : Version;

    public Solution CreateInstance() => (Solution)Activator.CreateInstance(Type)!;
}

/// <summary>Finds every <see cref="Solution"/> in the assembly using the naming convention.</summary>
public static partial class Registry
{
    [GeneratedRegex(@"(?:^|\.)Day(\d{1,2})$")]
    private static partial Regex DayNamespace();

    [GeneratedRegex(@"^Part([12])(?:_(\w+))?$")]
    private static partial Regex PartClass();

    private static readonly Lazy<IReadOnlyList<SolutionInfo>> _all = new(Discover);

    public static IReadOnlyList<SolutionInfo> All => _all.Value;

    public static IReadOnlyList<int> Days => All.Select(s => s.Day).Distinct().Order().ToList();

    /// <summary>Versions of one part, original first, then in natural order (v2, v3, ..., v10).</summary>
    public static IReadOnlyList<SolutionInfo> Versions(int day, int part) =>
        All.Where(s => s.Day == day && s.Part == part).ToList();

    /// <summary>The most recent version of a part (the last one in <see cref="Versions"/>).</summary>
    public static SolutionInfo? Latest(int day, int part) => Versions(day, part).LastOrDefault();

    /// <summary>Finds a version by label ("v2", "Fast", "original") or full class name ("Part2_v2").</summary>
    public static SolutionInfo? Find(int day, int part, string version)
    {
        var versions = Versions(day, part);
        return versions.FirstOrDefault(s =>
            string.Equals(s.Version, version, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(s.ClassName, version, StringComparison.OrdinalIgnoreCase) ||
            (s.IsOriginal && version.Equals("original", StringComparison.OrdinalIgnoreCase)));
    }

    private static IReadOnlyList<SolutionInfo> Discover()
    {
        var list = new List<SolutionInfo>();
        foreach (var type in Assembly.GetExecutingAssembly().GetTypes())
        {
            if (type.IsAbstract || !typeof(Solution).IsAssignableFrom(type) || type.Namespace is null)
                continue;

            var dayMatch = DayNamespace().Match(type.Namespace);
            var partMatch = PartClass().Match(type.Name);
            if (!dayMatch.Success || !partMatch.Success)
                continue;

            list.Add(new SolutionInfo(
                Day: int.Parse(dayMatch.Groups[1].Value),
                Part: int.Parse(partMatch.Groups[1].Value),
                Version: partMatch.Groups[2].Value,
                Type: type));
        }

        return list
            .OrderBy(s => s.Day)
            .ThenBy(s => s.Part)
            .ThenBy(s => s.IsOriginal ? 0 : 1)
            .ThenBy(s => s.Version, NaturalComparer.Instance)
            .ToList();
    }

    /// <summary>Compares "v2" &lt; "v10" by treating digit runs as numbers.</summary>
    private sealed partial class NaturalComparer : IComparer<string>
    {
        public static readonly NaturalComparer Instance = new();

        [GeneratedRegex(@"\d+|\D+")]
        private static partial Regex Chunks();

        public int Compare(string? a, string? b)
        {
            var ca = Chunks().Matches(a ?? "").Select(m => m.Value).ToArray();
            var cb = Chunks().Matches(b ?? "").Select(m => m.Value).ToArray();
            for (var i = 0; i < Math.Min(ca.Length, cb.Length); i++)
            {
                int c;
                if (long.TryParse(ca[i], out var na) && long.TryParse(cb[i], out var nb))
                    c = na.CompareTo(nb);
                else
                    c = string.Compare(ca[i], cb[i], StringComparison.OrdinalIgnoreCase);
                if (c != 0) return c;
            }
            return ca.Length.CompareTo(cb.Length);
        }
    }
}
