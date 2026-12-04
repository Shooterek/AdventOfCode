using BenchmarkDotNet.Running;

namespace AoE2026;

// Usage: dotnet run [day] [b]
//   day - number of the day to run (defaults to today's day of the month)
//   b   - benchmark the selected day instead of just solving it
internal class Program
{
    public static int SelectedDay { get; private set; } = DateTime.Now.Day;

    private static void Main(string[] args)
    {
        var dayArg = args.FirstOrDefault(arg => int.TryParse(arg, out _));
        if (dayArg is not null)
            SelectedDay = int.Parse(dayArg);

        if (args.Contains("b"))
        {
            BenchmarkRunner.Run<DayBenchmarks>();
            return;
        }

        var day = CreateDay(SelectedDay);

        day.RunFirstTask();

        day.RunSecondTask();
    }

    public static Day CreateDay(int dayNumber)
    {
        var type = Type.GetType($"AoE2026.Day{dayNumber}")
            ?? throw new InvalidOperationException($"Class AoE2026.Day{dayNumber} does not exist yet.");

        return (Day)Activator.CreateInstance(type)!;
    }
}
