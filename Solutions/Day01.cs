using AdventOfCode.Infrastructure;

namespace AdventOfCode.Solutions;

public class Day01 : ISolution
{
    public int Day => 1;

    public object? Part1(string input)
    {
        return input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .CountBy(id => id)
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Aggregate(1L, (acc, x) => acc * x.Key);
    }

    public object? Part2(string input)
    {
        return input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .CountBy(id => id)
            .OrderBy(x => x.Value)
            .Take(3)
            .Aggregate(1L, (acc, x) => acc * x.Key);
    }
}
