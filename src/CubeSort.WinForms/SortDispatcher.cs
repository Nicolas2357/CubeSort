using CubeSort.Core;

namespace CubeSort.WinForms;

/// <summary>Llama a CubeSorter con el tipo concreto que hay dentro de un Array.</summary>
internal static class SortDispatcher
{
    public static Array Sort(Array datos, DataKind tipo, SortDirection dir) => tipo switch
    {
        DataKind.Int => CubeSorter.Sort((int[])datos, dir).Sorted,
        DataKind.Double => CubeSorter.Sort((double[])datos, dir).Sorted,
        DataKind.Decimal => CubeSorter.Sort((decimal[])datos, dir).Sorted,
        DataKind.Char => CubeSorter.Sort((char[])datos, dir).Sorted,
        DataKind.String => CubeSorter.Sort((string[])datos, string.CompareOrdinal, dir).Sorted,
        _ => throw new ArgumentOutOfRangeException(nameof(tipo))
    };

    public static SortTrace Trace(Array datos, DataKind tipo, SortDirection dir, int lado) => tipo switch
    {
        DataKind.Int => CubeSorter.Trace((int[])datos, static (a, b) => a.CompareTo(b), dir, lado),
        DataKind.Double => CubeSorter.Trace((double[])datos, static (a, b) => a.CompareTo(b), dir, lado),
        DataKind.Decimal => CubeSorter.Trace((decimal[])datos, static (a, b) => a.CompareTo(b), dir, lado),
        DataKind.Char => CubeSorter.Trace((char[])datos, static (a, b) => a.CompareTo(b), dir, lado),
        DataKind.String => CubeSorter.Trace((string[])datos, string.CompareOrdinal, dir, lado),
        _ => throw new ArgumentOutOfRangeException(nameof(tipo))
    };
}