// Strategy: For each barcode, try every pattern length, starting from 1.
// For each position in the pattern, gather the characters found at that position in every repeating interval (ignoring '?').
// So if we're trying interval 3, we're making sure that every character at index 0,2,5,8,... matches and that every character at index 1,3,6,9,... matches as well.
// If they are all the same for every position, that length works: add it to the total and move to the next barcode.

namespace AoC.Days.Day04;

public class Part1 : Solution
{
    public override object? Solve(Input input)
    {
        int total = 0;

        foreach (string barcode in input.Lines)
        {
            for (int i = 0; i < barcode.Length; ++i)
            {
                bool isValid = true;

                for (int j = 0; j <= i; ++j)
                {
                    // Check every next characters of the same repeated index (ignoring '?') and see if it all matches.
                    var values = barcode.Where((value, index) => (index + j) % (i + 1) == 0 && value != '?').Distinct();

                    // If there is more than one value, we consider it invalid and try again with a bigger i index
                    if (values.Count() > 1)
                    {
                        isValid = false;
                        break;
                    }
                }

                if (isValid)
                {
                    total += i + 1;
                    break;
                }
            }
        }

        return total;
    }
}
