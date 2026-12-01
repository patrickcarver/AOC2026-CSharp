namespace AoC2026.Day01;

public static class Solver
{
    public static int Part1(string fileName) =>
        DoSolve(fileName, Comparer<int>.Create((a, b) => b.CompareTo(a)));
    
    public static int Part2(string fileName) =>
        DoSolve(fileName, Comparer<int>.Default);
    
    private static int DoSolve(string fileName, IComparer<int> comparer) =>
        File.ReadLines(fileName)
            .Select(int.Parse)
            .CountBy(id => id)
            .OrderBy(kv => kv.Value, comparer)
            .ThenBy(kv => kv.Key)
            .Select(kv => kv.Key)
            .Take(3)
            .Aggregate((x, y) => x * y);

}