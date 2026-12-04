using CubeSort.Core;

namespace CubeSort.WinForms;

public sealed partial class MainForm
{
    private Array? _datos;
    private DataKind _tipoDatos;

    private void WireEvents()
    {
        _btnGenerar.Click += (_, _) => Generar();
        _btnCargar.Click += (_, _) => Cargar();
        _btnOrdenar.Click += async (_, _) => await OrdenarAsync();
    }

    private void Generar()
    {
        var tipo = (DataKind)_cmbTipo.SelectedItem!;
        var escenario = (DataScenario)_cmbEscenario.SelectedItem!;
        int n = (int)_numTamano.Value;
        SetDatos(DataGenerator.Generate(tipo, n, escenario, Environment.TickCount), tipo);
    }

    private void Cargar()
    {
        using var dialogo = new OpenFileDialog { Title = "Cargar datos", Filter = "Texto o CSV (*.txt;*.csv)|*.txt;*.csv|Todos los archivos (*.*)|*.*" };
        if (dialogo.ShowDialog(this) != DialogResult.OK) return;
        var tipo = (DataKind)_cmbTipo.SelectedItem!;
        try
        {
            Array datos = DataParser.Parse(File.ReadAllText(dialogo.FileName), tipo);
            if (datos.Length == 0) throw new FormatException("El archivo no contiene datos.");
            SetDatos(datos, tipo);
        }
        catch (Exception ex) when (ex is FormatException or IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, "Error al cargar", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SetDatos(Array datos, DataKind tipo)
    {
        _datos = datos;
        _tipoDatos = tipo;
        Llenar(_lstOriginal, datos);
        _lblOriginal.Text = $"Lista original ({datos.Length:N0} elementos, {tipo})";
        _lstOrdenada.Items.Clear();
        _lblOrdenada.Text = "Lista ordenada";
        ResetStats();
        _btnOrdenar.Enabled = true;
    }

    private async Task OrdenarAsync()
    {
        if (_datos is null) return;
        var datos = _datos;
        var tipo = _tipoDatos;
        var direccion = (SortDirection)_cmbDireccion.SelectedItem!;
        SetOcupado(true);
        try
        {
            var (ordenado, stats, valido) = await Task.Run(() => Ordenar(datos, tipo, direccion));
            Llenar(_lstOrdenada, ordenado);
            _lblOrdenada.Text = $"Lista ordenada ({direccion})";
            _lblTiempo.Text = $"Tiempo: {stats.ElapsedMilliseconds:F3} ms ({stats.ElapsedTicks:N0} ticks)";
            _lblComparaciones.Text = $"Comparaciones: {stats.Comparisons:N0}";
            _lblMovimientos.Text = $"Movimientos: {stats.Movements:N0}";
            _lblCubo.Text = $"Lado del cubo: {stats.CubeSide}";
            _lblValidacion.Text = valido ? "Verificación: correcto" : "Verificación: ERROR";
            _lblValidacion.ForeColor = valido ? Color.DarkGreen : Color.Firebrick;
        }
        finally { SetOcupado(false); }
    }

    private static (Array Ordenado, SortStatistics Stats, bool Valido) Ordenar(Array datos, DataKind tipo, SortDirection dir) => tipo switch
    {
        DataKind.Int => Ejecutar((int[])datos, dir),
        DataKind.Double => Ejecutar((double[])datos, dir),
        DataKind.Decimal => Ejecutar((decimal[])datos, dir),
        DataKind.Char => Ejecutar((char[])datos, dir),
        DataKind.String => Ejecutar((string[])datos, string.CompareOrdinal, dir),
        _ => throw new ArgumentOutOfRangeException(nameof(tipo))
    };

    private static (Array, SortStatistics, bool) Ejecutar<T>(T[] datos, SortDirection dir) where T : IComparable<T>
    {
        var r = CubeSorter.Sort(datos, dir);
        return (r.Sorted, r.Statistics, SortValidator.IsSorted(r.Sorted, static (a, b) => a.CompareTo(b), dir));
    }

    private static (Array, SortStatistics, bool) Ejecutar<T>(T[] datos, Comparison<T> cmp, SortDirection dir)
    {
        var r = CubeSorter.Sort(datos, cmp, dir);
        return (r.Sorted, r.Statistics, SortValidator.IsSorted(r.Sorted, cmp, dir));
    }

    private static void Llenar(ListBox lista, Array datos)
    {
        var items = new object[datos.Length];
        for (int i = 0; i < datos.Length; i++) items[i] = DataParser.Format(datos.GetValue(i));
        lista.BeginUpdate();
        lista.Items.Clear();
        lista.Items.AddRange(items);
        lista.EndUpdate();
    }

    private void SetOcupado(bool ocupado)
    {
        UseWaitCursor = ocupado;
        _btnOrdenar.Enabled = !ocupado;
        _btnGenerar.Enabled = !ocupado;
        _btnCargar.Enabled = !ocupado;
    }

    private void ResetStats()
    {
        _lblTiempo.Text = "Tiempo: -";
        _lblComparaciones.Text = "Comparaciones: -";
        _lblMovimientos.Text = "Movimientos: -";
        _lblCubo.Text = "Lado del cubo: -";
        _lblValidacion.Text = "Verificación: -";
        _lblValidacion.ForeColor = SystemColors.ControlText;
    }
}
