using CubeSort.Core;
using CubeSort.Core.Benchmarking;
using ScottPlot;
using ScottPlot.WinForms;
using Color = System.Drawing.Color;
using Label = System.Windows.Forms.Label;
using Orientation = System.Windows.Forms.Orientation;

namespace CubeSort.WinForms;

/// <summary>Pestaña "Gráficas": tiempo, comparaciones y movimientos contra n, con curvas de referencia.</summary>
internal sealed class ChartsView : UserControl
{
    private static readonly string[] Metricas = ["Tiempo (ms)", "Comparaciones", "Movimientos"];

    private readonly ComboBox _cmbTipo = Ui.Combo(Enum.GetValues<DataKind>(), 200);
    private readonly ComboBox _cmbDireccion = Ui.Combo(Enum.GetValues<SortDirection>(), 200);
    private readonly ComboBox _cmbMetrica = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
    private readonly CheckBox _chkNLogN = new() { Text = "Referencia n·log2(n)", Checked = true, AutoSize = true };
    private readonly CheckBox _chkN = new() { Text = "Referencia n", Checked = true, AutoSize = true };
    private readonly NumericUpDown _numReps = new() { Minimum = 1, Maximum = 10, Value = 3, Width = 60 };
    private readonly Button _btnTipo = Ui.Button("Ejecutar benchmark del tipo");
    private readonly Button _btnTodos = Ui.Button("Ejecutar benchmark completo");
    private readonly Button _btnCargar = Ui.Button("Cargar CSV...");
    private readonly Button _btnExportar = Ui.Button("Exportar CSV...");
    private readonly Button _btnPng = Ui.Button("Guardar gráfica PNG...");
    private readonly ProgressBar _progress = new() { Width = 200, Height = 18 };
    private readonly Label _lblEstado = new()
    {
        AutoSize = true,
        MaximumSize = new Size(210, 0),
        Margin = new Padding(3, 6, 3, 3),
        Text = "Ejecuta el benchmark o carga el CSV de la app de consola."
    };

    private readonly FormsPlot _plot = new() { Dock = DockStyle.Fill };
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        RowHeadersVisible = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        BackgroundColor = Color.White
    };
    private readonly SplitContainer _split = new() { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal };

    private readonly List<BenchmarkRow> _rows = [];

    public ChartsView()
    {
        _cmbMetrica.Items.AddRange(Metricas);
        _cmbMetrica.SelectedIndex = 0;

        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Left,
            Width = 230,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(8)
        };
        panel.Controls.AddRange(
        [
            Ui.Caption("Tipo de dato:"), _cmbTipo,
            Ui.Caption("Dirección:"), _cmbDireccion,
            Ui.Caption("Métrica:"), _cmbMetrica,
            _chkNLogN, _chkN,
            Ui.Caption("Repeticiones por caso:"), _numReps,
            _btnTipo, _btnTodos, _btnCargar, _btnExportar, _btnPng,
            _progress, _lblEstado
        ]);

        _split.Panel1.Controls.Add(_plot);
        _split.Panel2.Controls.Add(_grid);
        Controls.Add(_split);
        Controls.Add(panel);

        _cmbTipo.SelectedIndexChanged += (_, _) => Dibujar();
        _cmbDireccion.SelectedIndexChanged += (_, _) => Dibujar();
        _cmbMetrica.SelectedIndexChanged += (_, _) => Dibujar();
        _chkNLogN.CheckedChanged += (_, _) => Dibujar();
        _chkN.CheckedChanged += (_, _) => Dibujar();
        _btnTipo.Click += async (_, _) => await EjecutarAsync((DataKind)_cmbTipo.SelectedItem!);
        _btnTodos.Click += async (_, _) => await EjecutarAsync(null);
        _btnCargar.Click += (_, _) => CargarCsv();
        _btnExportar.Click += (_, _) => ExportarCsv();
        _btnPng.Click += (_, _) => GuardarPng();

        Dibujar();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (_split.Height > 200) _split.SplitterDistance = (int)(_split.Height * 0.65);
    }

    private async Task EjecutarAsync(DataKind? soloTipo)
    {
        SortDirection[] direcciones = [SortDirection.Ascendente, SortDirection.Descendente];
        var runner = new BenchmarkRunner((int)_numReps.Value, direcciones);
        DataKind[] tipos = soloTipo is DataKind k ? [k] : Enum.GetValues<DataKind>();

        _progress.Value = 0;
        _progress.Maximum = runner.CasesPerKind * tipos.Length;
        IProgress<BenchmarkRow> progreso = new Progress<BenchmarkRow>(r =>
        {
            _progress.Value = Math.Min(_progress.Maximum, _progress.Value + 1);
            _lblEstado.Text = $"Ejecutando: {r.Tipo}, {r.Escenario}, {r.Direccion}, n = {r.Tamano:N0}";
        });
        runner.RowCompleted += progreso.Report;

        SetOcupado(true);
        try
        {
            await Task.Run(() =>
            {
                foreach (DataKind tipo in tipos) runner.Run(tipo);
            });

            _rows.RemoveAll(r => Array.IndexOf(tipos, r.Tipo) >= 0);
            _rows.AddRange(runner.Rows);

            int invalidos = runner.Rows.FindAll(r => !r.Valido).Count;
            _lblEstado.Text = $"Listo: {runner.Rows.Count} casos, {invalidos} inválidos.";
            Dibujar();
        }
        finally
        {
            SetOcupado(false);
        }
    }

    private void Dibujar()
    {
        Plot plot = _plot.Plot;
        plot.Clear();

        var tipo = (DataKind)_cmbTipo.SelectedItem!;
        var direccion = (SortDirection)_cmbDireccion.SelectedItem!;
        int metrica = _cmbMetrica.SelectedIndex;
        string nombre = Metricas[metrica];

        var filtradas = new List<BenchmarkRow>();
        double maxN = 0, yMayor = double.MinValue, yMenor = double.MaxValue;

        foreach (DataScenario escenario in Enum.GetValues<DataScenario>())
        {
            var xs = new List<double>();
            var ys = new List<double>();

            // Se recorre en el orden de BenchmarkRunner.Sizes, así no hace falta ordenar.
            foreach (int n in BenchmarkRunner.Sizes)
            {
                BenchmarkRow? fila = _rows.Find(r =>
                    r.Tipo == tipo && r.Direccion == direccion && r.Escenario == escenario && r.Tamano == n);
                if (fila is null) continue;

                filtradas.Add(fila);
                xs.Add(n);
                ys.Add(Valor(fila, metrica));
            }
            if (xs.Count == 0) continue;

            var serie = plot.Add.Scatter(xs.ToArray(), ys.ToArray());
            serie.LegendText = escenario.ToString();
            serie.LineWidth = 2;
            serie.MarkerSize = 7;

            double ultimoN = xs[^1], ultimoY = ys[^1];
            if (ultimoN > maxN) { maxN = ultimoN; yMayor = double.MinValue; yMenor = double.MaxValue; }
            if (ultimoN == maxN)
            {
                yMayor = Math.Max(yMayor, ultimoY);
                yMenor = Math.Min(yMenor, ultimoY);
            }
        }

        if (filtradas.Count > 0)
        {
            // Curvas teóricas escaladas para que coincidan con el peor y el mejor escenario en el n mayor.
            if (_chkNLogN.Checked)
                AgregarReferencia(plot, "n·log2(n) (escalada)", maxN, yMayor, n => n * Math.Log2(n), Colors.Gray);
            if (_chkN.Checked)
                AgregarReferencia(plot, "n (escalada)", maxN, yMenor, n => n, Colors.Black.WithAlpha(0.45));

            plot.Title($"{nombre} vs n  ({tipo}, {direccion})");
            plot.ShowLegend(Alignment.UpperLeft);
        }
        else
        {
            plot.Title("Sin datos: ejecuta el benchmark o carga un CSV");
        }

        plot.XLabel("n (elementos)");
        plot.YLabel(nombre);
        plot.Axes.AutoScale();
        _plot.Refresh();

        _grid.DataSource = filtradas;
        FormatoColumna("TiempoMs", "F3");
        FormatoColumna("TiempoTicks", "N0");
        FormatoColumna("Comparaciones", "N0");
        FormatoColumna("Movimientos", "N0");
        FormatoColumna("Tamano", "N0");
    }

    private static void AgregarReferencia(Plot plot, string nombre, double maxN, double yObjetivo, Func<double, double> f, ScottPlot.Color color)
    {
        if (maxN <= 1 || yObjetivo <= 0) return;

        const int Puntos = 60;
        double c = yObjetivo / f(maxN);
        var xs = new double[Puntos];
        var ys = new double[Puntos];
        for (int i = 0; i < Puntos; i++)
        {
            xs[i] = 2 + (maxN - 2) * i / (Puntos - 1);
            ys[i] = c * f(xs[i]);
        }

        var serie = plot.Add.Scatter(xs, ys);
        serie.LegendText = nombre;
        serie.LinePattern = LinePattern.Dashed;
        serie.MarkerSize = 0;
        serie.Color = color;
    }

    private static double Valor(BenchmarkRow r, int metrica) => metrica switch
    {
        0 => r.TiempoMs,
        1 => r.Comparaciones,
        _ => r.Movimientos
    };

    private void FormatoColumna(string nombre, string formato)
    {
        if (_grid.Columns[nombre] is DataGridViewColumn col) col.DefaultCellStyle.Format = formato;
    }

    private void CargarCsv()
    {
        using var dlg = new OpenFileDialog { Filter = "CSV (*.csv)|*.csv", Title = "Cargar resultados del benchmark" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            List<BenchmarkRow> leidas = BenchmarkCsv.Read(dlg.FileName);
            _rows.Clear();
            _rows.AddRange(leidas);
            _lblEstado.Text = $"CSV cargado: {leidas.Count} filas.";
            Dibujar();
        }
        catch (Exception ex) when (ex is FormatException or IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, "Error al cargar CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ExportarCsv()
    {
        if (_rows.Count == 0) return;
        using var dlg = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "resultados_cubesort.csv" };
        if (dlg.ShowDialog(this) == DialogResult.OK) BenchmarkCsv.Write(dlg.FileName, _rows);
    }

    private void GuardarPng()
    {
        var tipo = _cmbTipo.SelectedItem!.ToString()!.ToLowerInvariant();
        string metrica = _cmbMetrica.SelectedIndex switch { 0 => "tiempo", 1 => "comparaciones", _ => "movimientos" };
        using var dlg = new SaveFileDialog
        {
            Filter = "Imagen PNG (*.png)|*.png",
            FileName = $"grafica_{metrica}_{tipo}_{_cmbDireccion.SelectedItem!.ToString()!.ToLowerInvariant()}.png"
        };
        if (dlg.ShowDialog(this) == DialogResult.OK) _plot.Plot.SavePng(dlg.FileName, 1600, 900);
    }

    private void SetOcupado(bool ocupado)
    {
        UseWaitCursor = ocupado;
        _btnTipo.Enabled = _btnTodos.Enabled = _btnCargar.Enabled = _btnExportar.Enabled = !ocupado;
    }
}