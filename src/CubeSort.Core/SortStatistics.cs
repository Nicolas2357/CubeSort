using System.Diagnostics;

namespace CubeSort.Core;

/// <summary>Métricas de una ejecución de CubeSort.</summary>
/// <param name="ElementCount">Número de elementos ordenados.</param>
/// <param name="Comparisons">Comparaciones exactas entre elementos.</param>
/// <param name="Movements">Escrituras de elementos (colocación, desplazamientos, divisiones y salida).</param>
/// <param name="ElapsedTicks">Ticks de Stopwatch (frecuencia: Stopwatch.Frequency por segundo).</param>
/// <param name="CubeSide">Capacidad usada en cada eje del cubo.</param>
public sealed record SortStatistics(int ElementCount, long Comparisons, long Movements, long ElapsedTicks, int CubeSide)
{
    public double ElapsedMilliseconds => ElapsedTicks * 1000.0 / Stopwatch.Frequency;
}

/// <summary>Resultado del ordenamiento: arreglo ordenado (copia nueva) y métricas.</summary>
public sealed record SortResult<T>(T[] Sorted, SortStatistics Statistics);
