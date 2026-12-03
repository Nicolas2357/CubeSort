using CubeSort.Core;

namespace CubeSort.Benchmark;

public sealed class BenchmarkRunner(int repetitions, IReadOnlyList<SortDirection> directions)
{
    public static readonly int[] Sizes = [100, 1_000, 10_000, 50_000, 100_000];
    public List<BenchmarkRow> Rows { get; } = [];
    public event Action<BenchmarkRow>? RowCompleted;

    public void RunAll()
    {
        Run("int", DataGenerator.Ints, static (a, b) => a.CompareTo(b));
        Run("double", DataGenerator.Doubles, static (a, b) => a.CompareTo(b));
        Run("decimal", DataGenerator.Decimals, static (a, b) => a.CompareTo(b));
        Run("char", DataGenerator.Chars, static (a, b) => a.CompareTo(b));
        Run("string", DataGenerator.Strings, string.CompareOrdinal);
    }

    private void Run<T>(string typeName, Func<int, DataScenario, int, T[]> generate, Comparison<T> comparison)
    {
        CubeSorter.Sort(generate(1_000, DataScenario.Aleatorio, 1), comparison);
        foreach (DataScenario scenario in Enum.GetValues<DataScenario>())
        {
            foreach (int size in Sizes)
            {
                T[] data = generate(size, scenario, DataGenerator.DefaultSeed);
                foreach (SortDirection direction in directions)
                {
                    SortResult<T> result = null!;
                    double totalMs = 0;
                    for (int r = 0; r < repetitions; r++)
                    {
                        result = CubeSorter.Sort(data, comparison, direction);
                        totalMs += result.Statistics.ElapsedMilliseconds;
                    }
                    bool valid = SortValidator.MatchesReference(data, result.Sorted, comparison, direction);
                    var row = new BenchmarkRow(typeName, scenario, direction, size, totalMs / repetitions, result.Statistics.Comparisons, result.Statistics.Movements, valid);
                    Rows.Add(row);
                    RowCompleted?.Invoke(row);
                }
            }
        }
    }
}
