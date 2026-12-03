namespace AoC.Framework;

/// <summary>
/// Base class for every puzzle solution.
///
/// The framework discovers solutions by convention, no registration needed:
///   - Namespace ends in <c>DayNN</c>         → the day   (e.g. <c>AoC.Days.Day03</c>)
///   - Class is named <c>Part1</c> / <c>Part2</c> → the part
///   - Optional suffix <c>_label</c>           → an alternative version (e.g. <c>Part2_v2</c>, <c>Part2_Fast</c>)
/// </summary>
public abstract class Solution
{
    /// <summary>Solve the puzzle. Return anything; it is printed with ToString().</summary>
    public abstract object? Solve(Input input);
}
