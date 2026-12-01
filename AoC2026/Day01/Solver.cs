namespace AoC2026.Day01;

public static class Solver
{
    public static int Part1(string fileName) =>
        File.ReadLines(fileName)
            .Select(int.Parse)
            .CountBy(id => id)
            .OrderByDescending(kv => kv.Value)
            .ThenBy(kv => kv.Key)
            .Select(kv => kv.Key)
            .Take(3)
            .Aggregate((x, y) => x * y);
    
    public static int Part2(string fileName) =>
        File.ReadLines(fileName)
            .Select(int.Parse)
            .CountBy(id => id)
            .OrderBy(kv => kv.Value)
            .ThenBy(kv => kv.Key)
            .Select(kv => kv.Key)
            .Take(3)
            .Aggregate((x, y) => x * y);

}