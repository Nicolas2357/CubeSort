using System.Globalization;
using System.Text;

namespace CubeSort.Core.Benchmarking;

/// <summary>Guarda y lee resultados en CSV (coma como separador, punto decimal).</summary>
public static class BenchmarkCsv
{
    private const string Header = "Tipo,Escenario,Direccion,Tamano,TiempoMs,TiempoTicks,Comparaciones,Movimientos,Valido";
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static void Write(string path, IEnumerable<BenchmarkRow> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine(Header);

        foreach (var r in rows)
        {
            sb.Append(r.Tipo.ToString().ToLowerInvariant()).Append(',')
              .Append(r.Escenario).Append(',')
              .Append(r.Direccion).Append(',')
              .Append(r.Tamano.ToString(Inv)).Append(',')
              .Append(r.TiempoMs.ToString("F4", Inv)).Append(',')
              .Append(r.TiempoTicks.ToString(Inv)).Append(',')
              .Append(r.Comparaciones.ToString(Inv)).Append(',')
              .Append(r.Movimientos.ToString(Inv)).Append(',')
              .AppendLine(r.Valido ? "Si" : "No");
        }

        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    public static List<BenchmarkRow> Read(string path)
    {
        var rows = new List<BenchmarkRow>();
        string[] lines = File.ReadAllLines(path);

        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;
            string[] f = lines[i].Split(',');
            if (f.Length != 9) throw new FormatException($"Línea {i + 1}: se esperaban 9 columnas.");

            try
            {
                rows.Add(new BenchmarkRow(
                    Enum.Parse<DataKind>(f[0], ignoreCase: true),
                    Enum.Parse<DataScenario>(f[1], ignoreCase: true),
                    Enum.Parse<SortDirection>(f[2], ignoreCase: true),
                    int.Parse(f[3], Inv),
                    double.Parse(f[4], Inv),
                    long.Parse(f[5], Inv),
                    long.Parse(f[6], Inv),
                    long.Parse(f[7], Inv),
                    f[8].Trim() == "Si"));
            }
            catch (Exception ex) when (ex is ArgumentException or FormatException or OverflowException)
            {
                throw new FormatException($"Línea {i + 1} del CSV no es válida: {lines[i]}", ex);
            }
        }
        return rows;
    }
}