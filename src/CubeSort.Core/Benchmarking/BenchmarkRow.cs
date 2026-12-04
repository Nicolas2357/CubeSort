namespace CubeSort.Core.Benchmarking;

/// <summary>Una fila de resultados del benchmark.</summary>
public sealed record BenchmarkRow(
    DataKind Tipo,
    DataScenario Escenario,
    SortDirection Direccion,
    int Tamano,
    double TiempoMs,
    long TiempoTicks,
    long Comparaciones,
    long Movimientos,
    bool Valido);