namespace AoC.Framework;

/// <summary>A 2D integer point. X grows to the right, Y grows downward (like reading a grid).</summary>
public readonly record struct Point(int X, int Y)
{
    public static readonly Point Zero = new(0, 0);
    public static readonly Point Up = new(0, -1);
    public static readonly Point Down = new(0, 1);
    public static readonly Point Left = new(-1, 0);
    public static readonly Point Right = new(1, 0);

    /// <summary>Up, Right, Down, Left (clockwise).</summary>
    public static readonly Point[] Directions4 = [Up, Right, Down, Left];

    /// <summary>All 8 neighbouring directions, clockwise from Up.</summary>
    public static readonly Point[] Directions8 =
        [Up, new(1, -1), Right, new(1, 1), Down, new(-1, 1), Left, new(-1, -1)];

    public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
    public static Point operator -(Point a, Point b) => new(a.X - b.X, a.Y - b.Y);
    public static Point operator *(Point a, int k) => new(a.X * k, a.Y * k);
    public static Point operator -(Point a) => new(-a.X, -a.Y);

    public Point TurnRight() => new(-Y, X);
    public Point TurnLeft() => new(Y, -X);
    public int Manhattan(Point other) => Math.Abs(X - other.X) + Math.Abs(Y - other.Y);

    public IEnumerable<Point> Neighbors4()
    {
        var self = this;
        return Directions4.Select(d => self + d);
    }

    public IEnumerable<Point> Neighbors8()
    {
        var self = this;
        return Directions8.Select(d => self + d);
    }

    public override string ToString() => $"({X},{Y})";
}

/// <summary>A rectangular 2D grid indexed by (x, y) or <see cref="Point"/>.</summary>
public sealed class Grid<T>
{
    private readonly T[,] _cells;

    public Grid(int width, int height, T fill = default!)
    {
        _cells = new T[height, width];
        if (!EqualityComparer<T>.Default.Equals(fill, default!))
            foreach (var p in Points) this[p] = fill;
    }

    internal Grid(T[,] cells) => _cells = cells;

    public int Width => _cells.GetLength(1);
    public int Height => _cells.GetLength(0);

    public T this[int x, int y]
    {
        get => _cells[y, x];
        set => _cells[y, x] = value;
    }

    public T this[Point p]
    {
        get => _cells[p.Y, p.X];
        set => _cells[p.Y, p.X] = value;
    }

    public bool InBounds(Point p) => p.X >= 0 && p.Y >= 0 && p.X < Width && p.Y < Height;
    public bool InBounds(int x, int y) => InBounds(new Point(x, y));

    /// <summary>Returns the value at <paramref name="p"/>, or <paramref name="fallback"/> when out of bounds.</summary>
    public T GetOrDefault(Point p, T fallback = default!) => InBounds(p) ? this[p] : fallback;

    /// <summary>Every point in the grid, row by row.</summary>
    public IEnumerable<Point> Points
    {
        get
        {
            for (var y = 0; y < Height; y++)
            for (var x = 0; x < Width; x++)
                yield return new Point(x, y);
        }
    }

    public IEnumerable<Point> Neighbors4(Point p) => p.Neighbors4().Where(InBounds);
    public IEnumerable<Point> Neighbors8(Point p) => p.Neighbors8().Where(InBounds);

    /// <summary>All points whose value equals <paramref name="value"/>.</summary>
    /// <remarks>Returns a list built once, so looping over it repeatedly doesn't rescan the grid.</remarks>
    public List<Point> FindAll(T value)
    {
        var comparer = EqualityComparer<T>.Default;
        var found = new List<Point>();
        for (var y = 0; y < Height; y++)
        for (var x = 0; x < Width; x++)
            if (comparer.Equals(_cells[y, x], value))
                found.Add(new Point(x, y));
        return found;
    }

    /// <summary>The first point whose value equals <paramref name="value"/>.</summary>
    public Point Find(T value)
    {
        var comparer = EqualityComparer<T>.Default;
        for (var y = 0; y < Height; y++)
        for (var x = 0; x < Width; x++)
            if (comparer.Equals(_cells[y, x], value))
                return new Point(x, y);
        throw new InvalidOperationException($"Value '{value}' not found in grid.");
    }

    public Grid<T> Clone() => new((T[,])_cells.Clone());

    public override string ToString()
    {
        var sb = new StringBuilder();
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++) sb.Append(this[x, y]);
            if (y < Height - 1) sb.Append('\n');
        }
        return sb.ToString();
    }
}

public static class Grid
{
    public static Grid<char> FromLines(IReadOnlyList<string> lines) => FromLines(lines, c => c);

    public static Grid<T> FromLines<T>(IReadOnlyList<string> lines, Func<char, T> convert)
    {
        var height = lines.Count;
        var width = height == 0 ? 0 : lines.Max(l => l.Length);
        var cells = new T[height, width];
        for (var y = 0; y < height; y++)
        for (var x = 0; x < lines[y].Length; x++)
            cells[y, x] = convert(lines[y][x]);
        return new Grid<T>(cells);
    }
}
