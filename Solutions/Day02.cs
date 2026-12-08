using AdventOfCode.Infrastructure;
using Microsoft.OpenApi;

namespace AdventOfCode.Solutions;

public class Day02 : ISolution
{
    public int Day => 2;

    private const string Road = "roygbv"; // Repeated infinitely

    public object? Part1(string input)
    {
        var steps = 0;
        var current = Road.IndexOf('r');
        foreach (char c in input)
        {
            var next = Road.IndexOf(c);
            if (current == next)
            {
                steps += Road.Length; // One full lap
                continue;
            }
            var distance = (next - current + Road.Length) % Road.Length;
            steps += distance;
            current = next;
        }
        return steps;
    }

    public object? Part2(string input)
    {
        var longestRoad = String.Concat(
            input.OrderByDescending(x => (Road.IndexOf(x) + Road.Length - 1) % Road.Length)
        );

        return Part1(longestRoad);
    }
}
