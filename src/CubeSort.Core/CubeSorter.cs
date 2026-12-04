using System.Diagnostics;

namespace CubeSort.Core;

/// <summary>
/// Punto de entrada de CubeSort. El nombre proviene de Cypher y Sanz (1992); esta versión
/// sigue la implementación de Igor van den Hoven (2014), basada en un "binary cube".
/// Uso: CubeSorter.Sort(datos) con IComparable&lt;T&gt; o CubeSorter.Sort(datos, comparison).
/// El arreglo de entrada no se modifica; se devuelve una copia ordenada.
/// </summary>
public static class CubeSorter
{
    /// <summary>Valor para que el tamaño de los ejes se calcule a partir de n.</summary>
    public const int AutoCapacity = 0;

    /// <summary>Tamaño mínimo de un eje.</summary>
    public const int MinCapacity = 8;

    /// <summary>
    /// Lado del cubo: raíz cúbica de n (mínimo 8). Así los tres ejes crecen
    /// de forma pareja y la estructura se parece a un cubo.
    /// </summary>
    public static int CubeSideFor(int n) => Math.Max(MinCapacity, (int)Math.Ceiling(Math.Cbrt(n)));

    public static SortResult<T> Sort<T>(T[] data, SortDirection direction = SortDirection.Ascendente)
        where T : IComparable<T>
        => Sort(data, static (a, b) => a.CompareTo(b), direction);

    public static SortResult<T> Sort<T>(
        T[] data,
        Comparison<T> comparison,
        SortDirection direction = SortDirection.Ascendente,
        int blockCapacity = AutoCapacity,
        int planeCapacity = AutoCapacity)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(comparison);

        int side = CubeSideFor(data.Length);
        if (blockCapacity == AutoCapacity) blockCapacity = side;
        if (planeCapacity == AutoCapacity) planeCapacity = side;
        ArgumentOutOfRangeException.ThrowIfLessThan(blockCapacity, 4);
        ArgumentOutOfRangeException.ThrowIfLessThan(planeCapacity, 4);

        var comparer = new CountingComparer<T>(comparison, direction);
        var stopwatch = Stopwatch.StartNew();

        var cube = new Cube<T>(comparer, blockCapacity, planeCapacity);
        for (int i = 0; i < data.Length; i++)
        {
            cube.Insert(data[i]);
        }

        var sorted = new T[data.Length];
        cube.CopyTo(sorted);

        stopwatch.Stop();
        var stats = new SortStatistics(data.Length, comparer.Count, cube.Movements, stopwatch.ElapsedTicks, blockCapacity);
        return new SortResult<T>(sorted, stats);
    }

    /// <summary>Máximo de elementos para la animación paso a paso.</summary>
    public const int MaxTraceElements = 60;

    /// <summary>
    /// Ordena registrando cada paso (comparaciones por eje, inserciones, divisiones y
    /// recorrido final) para animarlo. Usa un cubo pequeño para que las divisiones se vean.
    /// </summary>
    public static SortTrace Trace<T>(T[] data, Comparison<T> comparison, SortDirection direction = SortDirection.Ascendente, int cubeSide = 4)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(comparison);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(data.Length, MaxTraceElements);
        ArgumentOutOfRangeException.ThrowIfLessThan(cubeSide, 4);

        var comparer = new CountingComparer<T>(comparison, direction);
        var cube = new Cube<T>(comparer, cubeSide, cubeSide);
        var steps = new List<CubeStep>();
        int current = -1;

        void Add(CubeStepKind kind, string text, int z, int y, int x) =>
            steps.Add(new CubeStep(kind, text, cube.Snapshot(), current, z, y, x,
                cube.OutputCount, comparer.Count, cube.Movements));

        cube.Trace = Add;
        var stopwatch = Stopwatch.StartNew();

        for (int i = 0; i < data.Length; i++)
        {
            current = i;
            Add(CubeStepKind.Tomar, $"Se toma el elemento #{i + 1} de la entrada: {DataParser.Format(data[i])}", -1, -1, -1);
            cube.Insert(data[i]);
        }

        current = data.Length;
        var sorted = new T[data.Length];
        cube.CopyTo(sorted);
        stopwatch.Stop();

        var stats = new SortStatistics(data.Length, comparer.Count, cube.Movements, stopwatch.ElapsedTicks, cubeSide);
        Add(CubeStepKind.Terminado,
            $"Terminado: {stats.Comparisons} comparaciones y {stats.Movements} movimientos", -1, -1, -1);

        var input = new string[data.Length];
        var output = new string[data.Length];
        for (int i = 0; i < data.Length; i++)
        {
            input[i] = DataParser.Format(data[i]);
            output[i] = DataParser.Format(sorted[i]);
        }
        return new SortTrace(input, output, cubeSide, steps, stats);
    }
}