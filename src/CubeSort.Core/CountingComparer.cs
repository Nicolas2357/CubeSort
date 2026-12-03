namespace CubeSort.Core;

/// <summary>
/// Envuelve una Comparison&lt;T&gt;, aplica la dirección y cuenta cada comparación.
/// En orden descendente se invierten los argumentos, así los iguales siguen
/// devolviendo 0 y el algoritmo conserva la estabilidad.
/// </summary>
public sealed class CountingComparer<T> : IComparer<T>
{
    private readonly Comparison<T> _comparison;
    private readonly bool _descending;

    public CountingComparer(Comparison<T> comparison, SortDirection direction = SortDirection.Ascendente)
    {
        ArgumentNullException.ThrowIfNull(comparison);
        _comparison = comparison;
        _descending = direction == SortDirection.Descendente;
    }

    public long Count { get; private set; }

    public int Compare(T? x, T? y)
    {
        Count++;
        return _descending ? _comparison(y!, x!) : _comparison(x!, y!);
    }

    public void Reset() => Count = 0;
}
