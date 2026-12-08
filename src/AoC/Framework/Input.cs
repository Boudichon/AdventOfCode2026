namespace AoC.Framework;

/// <summary>
/// The puzzle input with common parsing helpers. Line endings are normalized to '\n'
/// and trailing newlines are trimmed, so copy/paste quirks don't affect parsing.
/// </summary>
public sealed partial class Input
{
    private string? _flat;
    private string[]? _lines;
    private string[]? _blocks;
    private Grid<char>? _grid;

    public Input(string text)
    {
        Text = Normalize(text);
    }

    /// <summary>The whole input as one string.</summary>
    public string Text { get; }

    /// <summary>The whole input as one string with all line breaks removed.</summary>
    public string Flat => _flat ??= Text.Replace("\n", "");

    /// <summary>The input split into lines.</summary>
    public string[] Lines => _lines ??= Text.Length == 0 ? [] : Text.Split('\n');

    /// <summary>Sections of the input separated by blank lines.</summary>
    public string[] Blocks => _blocks ??= Text.Length == 0 ? [] : Text.Split("\n\n");

    /// <summary>Each blank-line separated section, split into lines.</summary>
    public string[][] BlockLines => Blocks.Select(b => b.Split('\n')).ToArray();

    /// <summary>
    /// The input as a 2D character grid, parsed once and then reused. It is the same instance on
    /// every access, so writes to it stick: call <c>Grid.Clone()</c> for a copy you can modify freely.
    /// </summary>
    public Grid<char> Grid => _grid ??= Framework.Grid.FromLines(Lines);

    /// <summary>The input as a 2D grid, converting each character.</summary>
    public Grid<T> GridOf<T>(Func<char, T> convert) => Framework.Grid.FromLines(Lines, convert);

    /// <summary>Every integer in the input (negative numbers included), in order.</summary>
    public int[] Ints() => Text.Ints();

    /// <summary>Every integer in the input as long (negative numbers included), in order.</summary>
    public long[] Longs() => Text.Longs();

    /// <summary>Applies <paramref name="parse"/> to every line.</summary>
    public T[] ParseLines<T>(Func<string, T> parse) => Lines.Select(parse).ToArray();

    public override string ToString() => Text;

    private static string Normalize(string text)
    {
        text = text.Replace("\r\n", "\n").Replace('\r', '\n');
        // Strip a UTF-8 BOM and trailing newlines left by pasting.
        return text.TrimStart('﻿').TrimEnd('\n');
    }
}

/// <summary>String helpers that are handy when parsing individual lines.</summary>
public static partial class StringExtensions
{
    [GeneratedRegex(@"-?\d+")]
    private static partial Regex NumberRegex();

    /// <summary>Every integer in the string (negative numbers included).</summary>
    public static int[] Ints(this string s) =>
        NumberRegex().Matches(s).Select(m => int.Parse(m.Value)).ToArray();

    /// <summary>Every integer in the string as long (negative numbers included).</summary>
    public static long[] Longs(this string s) =>
        NumberRegex().Matches(s).Select(m => long.Parse(m.Value)).ToArray();

    /// <summary>Splits on <paramref name="separator"/>, trimming entries and dropping empty ones.</summary>
    public static string[] SplitClean(this string s, string separator = " ") =>
        s.Split(separator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
