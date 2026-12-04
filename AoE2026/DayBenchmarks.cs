using AoE2026;
using BenchmarkDotNet.Attributes;

[InProcess]
[MemoryDiagnoser]
public class DayBenchmarks
{
    private Day benchmarkedDay = null!;

    [GlobalSetup]
    public void Setup()
    {
        this.benchmarkedDay = Program.CreateDay(Program.SelectedDay);
        this.benchmarkedDay.LoadInput();
    }

    [Benchmark]
    public void Part1() => this.benchmarkedDay.RunFirstTask();

    [Benchmark]
    public void Part2() => this.benchmarkedDay.RunSecondTask();
}
