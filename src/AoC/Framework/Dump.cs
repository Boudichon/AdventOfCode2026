using System.Collections;
using System.Runtime.CompilerServices;

namespace AoC.Framework;

/// <summary>Quick debug printing for use inside solutions.</summary>
public static class DumpExtensions
{
    /// <summary>
    /// Prints a value with its expression as the label, and returns it unchanged so it can be
    /// used in the middle of an expression. Collections print their contents:
    /// <code>
    /// numbers.Dump();                 // numbers: [3, 4, 2]
    /// pos.Dump("start");              // start: (2,0)
    /// var x = Parse(input).Dump();    // prints, then assigns
    /// </code>
    /// Output is shown on normal runs and discarded while benchmarking.
    /// </summary>
    public static T Dump<T>(this T value, string? label = null,
        [CallerArgumentExpression(nameof(value))] string? expression = null)
    {
        var text = Format(value);
        if (text.Contains('\n')) text = "\n" + text;   // multi-line values (grids) start on their own line
        Console.WriteLine($"{label ?? expression}: {text}");
        return value;
    }

    private static string Format(object? value) => value switch
    {
        null => "null",
        string s => s,
        IDictionary d => "{" + string.Join(", ", Entries(d).Select(e => $"{Format(e.Key)}: {Format(e.Value)}")) + "}",
        IEnumerable e => "[" + string.Join(", ", e.Cast<object?>().Select(Format)) + "]",
        _ => value.ToString() ?? "",
    };

    // IDictionary's own enumerator always yields DictionaryEntry, unlike foreach on a generic
    // Dictionary (which yields KeyValuePair).
    private static IEnumerable<DictionaryEntry> Entries(IDictionary d)
    {
        var it = d.GetEnumerator();
        while (it.MoveNext()) yield return it.Entry;
    }
}
