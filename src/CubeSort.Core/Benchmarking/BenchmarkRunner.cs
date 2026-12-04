namespace CubeSort.Core.Benchmarking;

/// <summary>
/// Ejecuta CubeSort para cada tipo, escenario, tamaño y dirección.
/// Lo usan la app de consola y la pestaña de gráficas de Windows Forms.
/// </summary>
public sealed class BenchmarkRunner(int repetitions, IReadOnlyList<SortDirection> directions)
{
    public static readonly int[] Sizes = [100, 1_000, 10_000, 50_000, 100_000];

    public List<BenchmarkRow> Rows { get; } = [];

    public event Action<BenchmarkRow>? RowCompleted;

    /// <summary>Número de casos que se ejecutan por cada tipo de dato.</summary>
    public int CasesPerKind => Sizes.Length * Enum.GetValues<DataScenario>().Length * directions.Count;

    public void RunAll()
    {
        foreach (DataKind kind in Enum.GetValues<DataKind>()) Run(kind);
    }

    public void Run(DataKind kind)
    {
        switch (kind)
        {
            case DataKind.Int: Run(kind, DataGenerator.Ints, static (a, b) => a.CompareTo(b)); break;
            case DataKind.Double: Run(kind, DataGenerator.Doubles, static (a, b) => a.CompareTo(b)); break;
            case DataKind.Decimal: Run(kind, DataGenerator.Decimals, static (a, b) => a.CompareTo(b)); break;
            case DataKind.Char: Run(kind, DataGenerator.Chars, static (a, b) => a.CompareTo(b)); break;
            case DataKind.String: Run(kind, DataGenerator.Strings, string.CompareOrdinal); break;
            default: throw new ArgumentOutOfRangeException(nameof(kind));
        }
    }

    private void Run<T>(DataKind kind, Func<int, DataScenario, int, T[]> generate, Comparison<T> comparison)
    {
        // Calentamiento (JIT) para no medir la compilación en la primera corrida.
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
                    long totalTicks = 0;
                    for (int r = 0; r < repetitions; r++)
                    {
                        result = CubeSorter.Sort(data, comparison, direction);
                        totalMs += result.Statistics.ElapsedMilliseconds;
                        totalTicks += result.Statistics.ElapsedTicks;
                    }

                    bool valid = SortValidator.MatchesReference(data, result.Sorted, comparison, direction);
                    var row = new BenchmarkRow(kind, scenario, direction, size, totalMs / repetitions, totalTicks / repetitions,
                        result.Statistics.Comparisons, result.Statistics.Movements, valid);

                    Rows.Add(row);
                    RowCompleted?.Invoke(row);
                }
            }
        }
    }
}