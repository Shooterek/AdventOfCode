using AoE2026.Utils;

namespace AoE2026;

public class Day1 : IntListDay
{
    protected override object FirstTask()
    {
        return this.Input
            .GroupBy(x => x)
            .Select(x => (x.Key, x.Count()))
            .OrderByDescending(x => x.Item2)
            .Take(3)
            .Aggregate(1, (curr, next) => curr * next.Key);
    }

    protected override object SecondTask()
    {
        return this.Input
            .GroupBy(x => x)
            .Select(x => (x.Key, x.Count()))
            .OrderBy(x => x.Item2)
            .Take(3)
            .Aggregate(1, (curr, next) => curr * next.Key);
    }
}
