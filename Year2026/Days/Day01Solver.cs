using Common;

namespace Year2026.Days;

public class Day01Solver : Solver
{
    public override object SolveChallenge1(string[] input)
    {
        var top = new Dictionary<int, int>();
        
        foreach (var line in input)
        {
            var value = int.Parse(line);
            var count = top.GetValueOrDefault(value, 0) + 1;
            top[value] = count;
        }

        return top
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Aggregate(1, (x, y) => x * y.Key);
    }

    public override object SolveChallenge2(string[] input)
    {
        var top = new Dictionary<int, int>();
        
        foreach (var line in input)
        {
            var value = int.Parse(line);
            var count = top.GetValueOrDefault(value, 0) + 1;
            top[value] = count;
        }

        return top
            .OrderBy(x => x.Value)
            .Take(3)
            .Aggregate(1, (x, y) => x * y.Key);
    }
}
