using System.Globalization;
using System.Text;

namespace CubeSort.Benchmark;

public static class CsvExporter
{
    public static void Write(string path, IEnumerable<BenchmarkRow> rows)
    {
        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.AppendLine("Tipo,Escenario,Direccion,Tamano,TiempoMs,Comparaciones,Movimientos,Valido");
        foreach (var r in rows)
        {
            sb.Append(r.Tipo).Append(',').Append(r.Escenario).Append(',').Append(r.Direccion).Append(',').Append(r.Tamano.ToString(inv)).Append(',').Append(r.TiempoMs.ToString("F4", inv)).Append(',').Append(r.Comparaciones.ToString(inv)).Append(',').Append(r.Movimientos.ToString(inv)).Append(',').AppendLine(r.Valido ? "Si" : "No");
        }
        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }
}
