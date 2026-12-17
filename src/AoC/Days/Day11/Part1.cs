namespace AoC.Days.Day11;

public class Part1 : Solution
{
    public override object? Solve(Input input)
    {
        long acc = 2026;

        foreach (string line in input.Lines)
        {
            var instruction = line.Replace("acc", acc.ToString()).Split(" = ")[1].Split(" if ");

            string baseInstruction = instruction[0];
            string? condition = instruction.Length > 1 ? instruction[1] : null;

            // Check Condition
            if (condition is not null)
            {
                var conditionParts = condition.Split(' ');

                if (conditionParts[1] == "<")
                {
                    if (long.Parse(conditionParts[0]) >= long.Parse(conditionParts[2])) continue;
                }
                else if (conditionParts[1] == ">")
                {
                    if (long.Parse(conditionParts[0]) <= long.Parse(conditionParts[2])) continue;
                }
            }

            // Apply change
            var baseParts = baseInstruction.Split(' ');
            if (baseParts[1] == "+")
            {
                acc = long.Parse(baseParts[0]) + long.Parse(baseParts[2]);
            }
            else if (baseParts[1] == "-")
            {
                acc = long.Parse(baseParts[0]) - long.Parse(baseParts[2]);
            }
        }

        return acc;
    }
}
