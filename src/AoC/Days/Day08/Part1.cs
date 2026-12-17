namespace AoC.Days.Day08;

public class Part1 : Solution
{
    public override object? Solve(Input input)
    {
        string seed = input.Lines[0].Split(' ')[1];
        int start = input.Lines[1].Ints()[0];
        int length = input.Lines[2].Ints()[0];

        string expandedSeed = seed;
        int index = 0;

        while (expandedSeed.Length < start + length)
        {
            string toAdd = new([.. expandedSeed.Substring(index, index + 1).Reverse()]);
            expandedSeed += toAdd;
            index++;
        }

        return expandedSeed.Substring(start - 1, length);
    }
}
