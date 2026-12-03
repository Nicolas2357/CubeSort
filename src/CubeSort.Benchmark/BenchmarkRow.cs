using CubeSort.Core;

namespace CubeSort.Benchmark;

public sealed record BenchmarkRow(string Tipo, DataScenario Escenario, SortDirection Direccion, int Tamano, double TiempoMs, long Comparaciones, long Movimientos, bool Valido);
