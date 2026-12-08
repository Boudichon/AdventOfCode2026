# Advent of Code 2026

This is my attempt at [Advent of Code 2026](https://adventofcode.com/2026).

- **The framework** (runner, CLI, input handling, project setup) was mostly generated with Claude.
- **The solutions** in [`src/AoC/Days`](src/AoC/Days) are entirely my own code.

---

A small C# framework (.NET 10 + Spectre.Console) for solving Advent of Code puzzles by hand.

## Daily workflow

```powershell
.\aoc new 4        # creates Days/Day04/Part1.cs, Part2.cs, and empty Inputs/day04.example.txt + day04.txt
# paste the example from the puzzle text into src/AoC/Inputs/day04.example.txt
# write Part1.Solve(...)
.\aoc 4 1 -e       # run part 1 on the example
# paste your real input into src/AoC/Inputs/day04.txt
.\aoc 4 1          # run part 1 on your real input
# write Part2.Solve(...)
.\aoc 4 2 -e       # part 2 on the example
.\aoc 4 2          # part 2 on your real input
```

## Example vs. real input

| File | Used by |
|---|---|
| `Inputs/day04.txt` | normal runs |
| `Inputs/day04.example.txt` | runs with `-e` (`--example`) |
| `Inputs/day04.example2.txt` | optional: part 2 with `-e`, when part 2 has its own example |

Part 2 with `-e` uses `example2` if it has content, otherwise `example`. Example runs have a yellow
**EXAMPLE INPUT** title, so you don't submit an example answer by mistake.

### Several examples, with expected answers

An example file can hold several examples. End each one with a `---` line, followed by the answer
the puzzle gives (optional):

```
roygbv
--- 11
vbgyor
--- 30
vvvvvv
--- 35
```

`.\aoc 4 1 -e` runs every example, shows the expected answer next to yours with ✓ / ✗, and prints
a summary line. `.\aoc 4 1 -e 2` runs only example 2 (the menu asks which one). Examples can span several lines; everything above a `---` line belongs to that example.
A file without `---` lines is a single example.

- A single answer (`--- 11`) is part 1's in `example.txt`, and part 2's in `example2.txt`.
- When part 2 reuses part 1's examples, give both answers: `--- 11 | 42`.
- A line like `--- scanner 0 ---` (dashes at both ends) is treated as input, not as a separator.

`-e` also works with `bench`; it uses the first example, or the one you name (`-e 2`).

Run `.\aoc` with no arguments for an interactive menu. Run `.\aoc --help` to see every command.

> `aoc.cmd` runs `dotnet run -c Release` on the project, so every call rebuilds whatever you changed.
> In an IDE, run the `AoC` project with the same arguments (e.g. `4 1`).

## Writing a solution

```csharp
namespace AoC.Days.Day04;

public class Part1 : Solution
{
    public override object? Solve(Input input)
    {
        return input.Lines.Sum(line => line.Ints().Max());
    }
}
```

Solutions are discovered by naming convention, so there's nothing to register:

| Convention | Meaning |
|---|---|
| namespace ends in `Day04` | day 4 |
| class `Part1` / `Part2` | the part (the original version) |
| class `Part2_v2`, `Part2_Fast`... | an alternative version of part 2 |

`Solve` can return anything (int, long, string...). It's printed with `ToString()`.
An unfinished part that throws `NotImplementedException` shows as **not solved yet**.

### `Input` helpers

| Member | Gives you |
|---|---|
| `input.Text` | the whole input (`\r\n` normalized, trailing newlines trimmed) |
| `input.Lines` | `string[]` of lines |
| `input.Blocks` / `input.BlockLines` | sections separated by blank lines |
| `input.Grid` / `input.GridOf(c => c - '0')` | a `Grid<T>` with `[x, y]`, `[Point]`, `InBounds`, `Neighbors4/8`, `Find`, `FindAll` (a `List<Point>`). `input.Grid` is parsed once and shared, so `Clone()` it before modifying |
| `input.Ints()` / `input.Longs()` | every number in the input (negatives included) |
| `"a 1 b -2".Ints()` | the same helpers on any string, plus `SplitClean()` |

`Point` has `Up/Down/Left/Right`, `Directions4/8`, `+ - *`, `TurnLeft/TurnRight` and `Manhattan`.

### Sharing code between part 1 and part 2

- **Inheritance:** `public class Part2 : Part1`, with the parsing in a `protected` method of Part1:
  ```csharp
  public class Part1 : Solution
  {
      public override object? Solve(Input input) => Parse(input).Sum();
      protected static int[] Parse(Input input) => input.Ints();
  }

  public class Part2 : Part1
  {
      public override object? Solve(Input input) => Parse(input).Max();
  }
  ```
- **Shared file:** put a `static class Shared` in `Days/Day04/Shared.cs`, then call `Shared.Parse(input)` from both parts:
  ```csharp
  namespace AoC.Days.Day04;

  internal static class Shared
  {
      public static long[] Parse(Input input) => input.Longs();
  }
  ```

### Helpers shared by every puzzle

Put them in `src/AoC/Helpers/` (namespace `AoC.Helpers`). They're available in every day with no
`using` line. `Helpers/Utils.cs` is a starting point with `Utils.Gcd` and `Utils.Lcm`:

```csharp
namespace AoC.Helpers;

public static class Utils
{
    public static long Lcm(long a, long b) => a / Gcd(a, b) * b;      // call: Utils.Lcm(a, b)
}

public static class EnumerableExtensions
{
    public static long Product(this IEnumerable<long> xs) => xs.Aggregate(1L, (a, b) => a * b);   // call: numbers.Product()
}
```

Add as many files there as you like. Avoid naming a class `Helpers`: it would clash with the namespace.

## Seeing what your variables contain

`Console.WriteLine` works anywhere in `Solve`; the output appears under a `▸ Day 4 part 1` header,
before the answers table. For collections, use `Dump()`, which shows contents and labels itself:

```csharp
var numbers = input.Ints().Dump();     // numbers: [3, 4, 2]
pos.Dump("start");                     // start: (2,0)
seen.Dump();                           // seen: {a: 1, b: 2}
grid.Dump();                           // grid: (then the grid, line by line)
```

`Dump()` returns the value, so you can add it in the middle of an expression without restructuring code.
Output is shown on normal runs and discarded during `bench`.

## Trying again (optimizing without losing the old solution)

```powershell
.\aoc try 4 2              # copies the latest version into Part2_v2.cs (class renamed)
.\aoc try 4 2 --name Fast  # or pick the name: Part2_Fast.cs
```

Edit the copy, then compare:

```powershell
.\aoc 4 2 --all            # runs every version; answers that differ from the original are flagged red
.\aoc bench 4 2            # warmup + many runs: median / min / allocations, speedup vs original
.\aoc 4 2 --version v2     # run just one version
```

`.\aoc 4` runs the **latest** version of each part. If an attempt doesn't work out, delete its file.

> Keep helper types in a separate file (like `Shared.cs`) rather than in `Part2.cs`.
> `try` copies the whole file, so a helper class defined there would end up declared twice.

## Layout

```
aoc.cmd                     launcher
src/AoC/
  Days/DayNN/PartN*.cs      your solutions
  Inputs/dayNN*.txt         your pasted inputs and examples (gitignored)
  Helpers/                  your helpers shared by every puzzle
  Framework/                runner, registry, benchmark, scaffolding, CLI + menu
```
