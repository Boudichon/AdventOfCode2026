# Advent of Code 2026

A small C# framework (.NET 9 + Spectre.Console) for solving Advent of Code puzzles by hand.

## Daily workflow

```powershell
.\aoc new 4        # creates Days/Day04/Part1.cs, Part2.cs and an empty Inputs/day04.txt
# paste your puzzle input into src/AoC/Inputs/day04.txt
# write Part1.Solve(...)
.\aoc 4 1          # run part 1
# write Part2.Solve(...)
.\aoc 4            # run both parts
```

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
| `input.Grid` / `input.GridOf(c => c - '0')` | a `Grid<T>` with `[x, y]`, `[Point]`, `InBounds`, `Neighbors4/8`, `Find`, `FindAll` |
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
- **Shared file:** put a `static class Shared` in `Days/Day04/Shared.cs`.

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
  Inputs/dayNN.txt          your pasted inputs (gitignored)
  Framework/                runner, registry, benchmark, scaffolding, CLI + menu
```
