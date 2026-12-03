namespace CubeSort.Core;

/// <summary>Métricas de una ejecución de CubeSort.</summary>
/// <param name="ElementCount">Número de elementos ordenados.</param>
/// <param name="Comparisons">Comparaciones exactas entre elementos.</param>
/// <param name="Movements">Escrituras de elementos (colocación, desplazamientos, divisiones y salida).</param>
/// <param name="Elapsed">Tiempo medido con Stopwatch.</param>
public sealed record SortStatistics(int ElementCount, long Comparisons, long Movements, TimeSpan Elapsed)
{
    public double ElapsedMilliseconds => Elapsed.TotalMilliseconds;
}

/// <summary>Resultado del ordenamiento: arreglo ordenado (copia nueva) y métricas.</summary>
public sealed record SortResult<T>(T[] Sorted, SortStatistics Statistics);
