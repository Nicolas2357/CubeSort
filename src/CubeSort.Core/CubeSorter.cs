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
}