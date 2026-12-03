using System.Diagnostics;

namespace CubeSort.Core;

/// <summary>
/// Punto de entrada de CubeSort (Gert Boddaert, 2014).
/// Uso: CubeSorter.Sort(datos) con IComparable&lt;T&gt; o CubeSorter.Sort(datos, comparison).
/// El arreglo de entrada no se modifica; se devuelve una copia ordenada.
/// </summary>
public static class CubeSorter
{
    /// <summary>Capacidad de cada bloque de claves (eje X).</summary>
    public const int DefaultBlockCapacity = 64;

    /// <summary>Capacidad de bloques por plano (eje Y).</summary>
    public const int DefaultPlaneCapacity = 64;

    public static SortResult<T> Sort<T>(T[] data, SortDirection direction = SortDirection.Ascendente)
        where T : IComparable<T>
        => Sort(data, static (a, b) => a.CompareTo(b), direction);

    public static SortResult<T> Sort<T>(
        T[] data,
        Comparison<T> comparison,
        SortDirection direction = SortDirection.Ascendente,
        int blockCapacity = DefaultBlockCapacity,
        int planeCapacity = DefaultPlaneCapacity)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(comparison);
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
        var stats = new SortStatistics(data.Length, comparer.Count, cube.Movements, stopwatch.Elapsed);
        return new SortResult<T>(sorted, stats);
    }
}
