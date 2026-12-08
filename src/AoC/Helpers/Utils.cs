namespace AoC.Helpers;

// Your own helpers, usable from every puzzle with no `using` line (see GlobalUsings.cs).
// Add as many files to this folder as you like; keep them in the AoC.Helpers namespace.
//
// Two styles:
//   - plain static methods:      Utils.Gcd(a, b)
//   - extension methods (`this`): numbers.Product()
public static class Utils
{
    public static int Wrap(int value, int min, int max)
    {
        int range = max - min + 1;
        return ((value - min) % range + range) % range + min;
    }

    public static long Gcd(long a, long b) => b == 0 ? Math.Abs(a) : Gcd(b, a % b);

    public static long Lcm(long a, long b) => a / Gcd(a, b) * b;
}
