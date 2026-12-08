// Strategy: Split the input into a list of buttons.
// Starting from 0, press every button on every number, until no new numbers appear.
// Ignore any number longer than 4 digits.
// Keep a list of every number already reached, only new unique numbers are pressed again on the next round.
// There is no point in continuing with a number that we already reached in a previous step, all its potential outcomes have already been solved.
// Sum every number found.

namespace AoC.Days.Day05;

public class Part2 : Solution
{
    private readonly List<int> SolvedValues = [];

    public override object? Solve(Input input)
    {
        // We get a bunch on commands.
        // split every command in a list.
        string[] buttons = input.Text.Replace("[", "").Replace("]", "").Split();

        // Apply every commands until solved, starting with 0.
        List<int> values = [0];

        // Continue as long as we have unsolved values
        while (values.Count != 0)
        {
            // Apply every commands on every previous numbers.
            values = ApplyButtons(values, buttons);
        }

        // Add everything and return it
        return SolvedValues.Sum();
    }

    private List<int> ApplyButtons(List<int> initialValues, string[] buttons)
    {
        List<int> results = [];

        foreach (int value in initialValues)
        {
            foreach (string button in buttons)
            {
                int result = ParseButton(value, button);

                // Ignore it if it's more than length 4
                if (result.ToString().Length > 4) continue;

                // If it's already been solved previously, we ignore it because we already know all the potential combinations
                if (!SolvedValues.Contains(result))
                {
                    SolvedValues.Add(result);

                    results.Add(result);
                }
            }
        }

        // Save the results and remove duplicates.
        return [.. results.Distinct()];
    }

    private static int ParseButton(int initialValue, string button)
    {
        // [*A]
        if (button.StartsWith('*'))
        {
            return initialValue * int.Parse(button[1..]);
        }
        // [/A]
        if (button.StartsWith('/'))
        {
            return initialValue / int.Parse(button[1..]);
        }
        // [A->B]
        if (button.Contains("->"))
        {
            var replacements = button.Split("->");

            return int.Parse(initialValue.ToString().Replace(replacements[0], replacements[1]));
        }
        // [bksp]
        if (button == "bksp")
        {
            return initialValue / 10;
        }
        // [oct]
        if (button == "oct")
        {
            return int.Parse(Convert.ToString(initialValue, 8));
        }
        // [A]
        return int.Parse(initialValue + button);
    }
}
