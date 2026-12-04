using CubeSort.Core;
using CubeSort.Core.Benchmarking;
using CubeSort.Core;

int reps = 3;
string output = "resultados_cubesort.csv";
bool onlyAscending = false;

for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--reps" when i + 1 < args.Length && int.TryParse(args[i + 1], out int n) && n > 0:
            reps = n; i++; break;
        case "--out" when i + 1 < args.Length:
            output = args[++i]; break;
        case "--solo-asc":
            onlyAscending = true; break;
        default:
            Console.WriteLine($"Argumento ignorado: {args[i]}"); break;
    }
}

SortDirection[] directions = onlyAscending
    ? [SortDirection.Ascendente]
    : [SortDirection.Ascendente, SortDirection.Descendente];

Console.WriteLine("=== Benchmark CubeSort ===");
Console.WriteLine($"Repeticiones por caso: {reps} (se reporta el tiempo promedio)");
Console.WriteLine($"Prueba de estabilidad: {(SortValidator.IsStable() ? "OK" : "FALLÓ")}");
Console.WriteLine($"Frecuencia de Stopwatch: {System.Diagnostics.Stopwatch.Frequency:N0} ticks por segundo");
Console.WriteLine();

const string Format = "{0,-8} {1,-10} {2,-12} {3,9} {4,12} {5,12} {6,14} {7,14} {8,7}";
Console.WriteLine(Format, "Tipo", "Escenario", "Dirección", "Tamaño", "Tiempo(ms)", "Ticks", "Comparaciones", "Movimientos", "Válido");
Console.WriteLine(new string('-', 107));

var runner = new BenchmarkRunner(reps, directions);
runner.RowCompleted += r => Console.WriteLine(Format,
   r.Tipo.ToString().ToLowerInvariant(), r.Escenario, r.Direccion, r.Tamano.ToString("N0"), r.TiempoMs.ToString("F3"), r.TiempoTicks.ToString("N0"),

 r.Comparaciones.ToString("N0"), r.Movimientos.ToString("N0"), r.Valido ? "Sí" : "NO");

runner.RunAll();

BenchmarkCsv.Write(output, runner.Rows);
int invalid = runner.Rows.Count(r => !r.Valido);
Console.WriteLine();
Console.WriteLine($"Casos ejecutados: {runner.Rows.Count}. Inválidos: {invalid}.");
Console.WriteLine($"CSV exportado en: {Path.GetFullPath(output)}");
return invalid == 0 ? 0 : 1;
