using CubeSort.Core;

namespace CubeSort.WinForms;

/// <summary>Pestaña "Paso a paso": animación de cómo Cubesort arma y recorre el cubo.</summary>
internal sealed class StepByStepView : UserControl
{
    private readonly ComboBox _cmbTipo = Ui.Combo(Enum.GetValues<DataKind>());
    private readonly ComboBox _cmbEscenario = Ui.Combo(Enum.GetValues<DataScenario>());
    private readonly ComboBox _cmbDireccion = Ui.Combo(Enum.GetValues<SortDirection>());
    private readonly NumericUpDown _numCantidad = new() { Minimum = 2, Maximum = CubeSorter.MaxTraceElements, Value = 16, Width = 60 };
    private readonly NumericUpDown _numLado = new() { Minimum = 4, Maximum = 8, Value = 4, Width = 50 };
    private readonly Button _btnGenerar = Ui.Button("Generar");
    private readonly TextBox _txtDatos = new() { Dock = DockStyle.Fill, Font = new Font("Consolas", 10f) };
    private readonly Button _btnPreparar = Ui.Button("Preparar");

    private readonly Button _btnInicio = Ui.Button("|◀ Inicio");
    private readonly Button _btnAnterior = Ui.Button("◀ Anterior");
    private readonly Button _btnPlay = Ui.Button("▶ Reproducir");
    private readonly Button _btnSiguiente = Ui.Button("Siguiente ▶");
    private readonly Button _btnFinal = Ui.Button("Final ▶|");
    private readonly TrackBar _trkVelocidad = new() { Minimum = 1, Maximum = 10, Value = 4, Width = 140, TickStyle = TickStyle.None };
    private readonly Label _lblPaso = Ui.Caption("Paso 0 de 0");

    private readonly Label _lblDescripcion = new()
    {
        Dock = DockStyle.Top,
        Height = 34,
        Padding = new Padding(10, 6, 6, 0),
        Font = new Font("Segoe UI", 11f, FontStyle.Bold),
        ForeColor = Color.FromArgb(30, 60, 110)
    };
    private readonly Label _lblContadores = new() { Dock = DockStyle.Top, Height = 24, Padding = new Padding(10, 2, 6, 0) };
    private readonly CubeView _view = new() { Dock = DockStyle.Fill };
    private readonly System.Windows.Forms.Timer _timer = new();

    private SortTrace? _trace;
    private int _index;

    public StepByStepView()
    {
        var fila1 = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6, 6, 6, 0) };
        fila1.Controls.AddRange(
        [
            Ui.Caption("Tipo:"), _cmbTipo, Ui.Caption("Cantidad:"), _numCantidad,
            Ui.Caption("Escenario:"), _cmbEscenario, Ui.Caption("Dirección:"), _cmbDireccion,
            Ui.Caption("Lado del cubo:"), _numLado, _btnGenerar
        ]);

        var fila2 = new TableLayoutPanel { Dock = DockStyle.Top, Height = 36, ColumnCount = 3, Padding = new Padding(6, 2, 6, 2) };
        fila2.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        fila2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        fila2.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        fila2.Controls.Add(Ui.Caption("Datos:"), 0, 0);
        fila2.Controls.Add(_txtDatos, 1, 0);
        fila2.Controls.Add(_btnPreparar, 2, 0);

        var fila3 = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6, 0, 6, 0) };
        fila3.Controls.AddRange(
        [
            _btnInicio, _btnAnterior, _btnPlay, _btnSiguiente, _btnFinal,
            Ui.Caption("Velocidad:"), _trkVelocidad, _lblPaso
        ]);

        // Dock: primero el que llena, luego los de arriba de abajo hacia arriba.
        Controls.Add(_view);
        Controls.Add(_lblContadores);
        Controls.Add(_lblDescripcion);
        Controls.Add(fila3);
        Controls.Add(fila2);
        Controls.Add(fila1);

        _btnGenerar.Click += (_, _) => Generar();
        _btnPreparar.Click += (_, _) => Preparar();
        _btnInicio.Click += (_, _) => IrA(0);
        _btnAnterior.Click += (_, _) => IrA(_index - 1);
        _btnSiguiente.Click += (_, _) => IrA(_index + 1);
        _btnFinal.Click += (_, _) => IrA(int.MaxValue);
        _btnPlay.Click += (_, _) => AlternarReproduccion();
        _trkVelocidad.ValueChanged += (_, _) => _timer.Interval = Intervalo();
        _timer.Interval = Intervalo();
        _timer.Tick += (_, _) => Avanzar();

        Generar();
        Preparar();
    }

    private int Intervalo() => 2000 / _trkVelocidad.Value;

    private void Generar()
    {
        var tipo = (DataKind)_cmbTipo.SelectedItem!;
        var escenario = (DataScenario)_cmbEscenario.SelectedItem!;
        int n = (int)_numCantidad.Value;
        var rng = new Random();

        // Valores cortos para que quepan en las casillas.
        Array datos = tipo switch
        {
            DataKind.Int => Llenar(n, () => rng.Next(0, 100)),
            DataKind.Double => Llenar(n, () => Math.Round(rng.NextDouble() * 100, 1)),
            DataKind.Decimal => Llenar(n, () => Math.Round((decimal)(rng.NextDouble() * 100), 2)),
            _ => DataGenerator.Generate(tipo, n, DataScenario.Aleatorio, rng.Next())
        };

        // Los escenarios ordenado e invertido se preparan con el mismo CubeSort.
        if (escenario != DataScenario.Aleatorio)
        {
            var dir = escenario == DataScenario.Ordenado ? SortDirection.Ascendente : SortDirection.Descendente;
            datos = SortDispatcher.Sort(datos, tipo, dir);
        }

        var textos = new string[datos.Length];
        for (int i = 0; i < datos.Length; i++) textos[i] = DataParser.Format(datos.GetValue(i));
        _txtDatos.Text = string.Join(", ", textos);
    }

    private static T[] Llenar<T>(int n, Func<T> valor)
    {
        var a = new T[n];
        for (int i = 0; i < n; i++) a[i] = valor();
        return a;
    }

    private void Preparar()
    {
        Detener();
        var tipo = (DataKind)_cmbTipo.SelectedItem!;
        var direccion = (SortDirection)_cmbDireccion.SelectedItem!;

        try
        {
            Array datos = DataParser.Parse(_txtDatos.Text, tipo);
            if (datos.Length == 0) throw new FormatException("Escribe o genera al menos un dato.");
            if (datos.Length > CubeSorter.MaxTraceElements)
                throw new FormatException($"La animación admite hasta {CubeSorter.MaxTraceElements} datos.");

            _trace = SortDispatcher.Trace(datos, tipo, direccion, (int)_numLado.Value);
            IrA(0);
        }
        catch (FormatException ex)
        {
            MessageBox.Show(this, ex.Message, "Datos no válidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void IrA(int indice)
    {
        if (_trace is null) return;
        _index = Math.Clamp(indice, 0, _trace.Steps.Count - 1);
        CubeStep paso = _trace.Steps[_index];

        int bloques = 0;
        foreach (var plano in paso.Cube) bloques += plano.Length;

        _view.Display(_trace, paso);
        _lblPaso.Text = $"Paso {_index + 1} de {_trace.Steps.Count}";
        _lblDescripcion.Text = paso.Description;
        _lblContadores.Text = $"Comparaciones: {paso.Comparisons}     Movimientos: {paso.Movements}     " +
                              $"Planos: {paso.Cube.Length}     Bloques: {bloques}";

        bool alFinal = _index == _trace.Steps.Count - 1;
        _btnInicio.Enabled = _btnAnterior.Enabled = _index > 0;
        _btnSiguiente.Enabled = _btnFinal.Enabled = !alFinal;
        if (alFinal) Detener();
    }

    private void Avanzar() => IrA(_index + 1);

    private void AlternarReproduccion()
    {
        if (_trace is null) return;
        if (_timer.Enabled)
        {
            Detener();
            return;
        }
        if (_index == _trace.Steps.Count - 1) IrA(0);
        _timer.Start();
        _btnPlay.Text = "❚❚ Pausa";
    }

    private void Detener()
    {
        _timer.Stop();
        _btnPlay.Text = "▶ Reproducir";
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _timer.Dispose();
        base.Dispose(disposing);
    }
}