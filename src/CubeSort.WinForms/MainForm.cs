using CubeSort.Core;

namespace CubeSort.WinForms;

public sealed partial class MainForm : Form
{
    private readonly ComboBox _cmbTipo = NewCombo(Enum.GetValues<DataKind>());
    private readonly ComboBox _cmbEscenario = NewCombo(Enum.GetValues<DataScenario>());
    private readonly ComboBox _cmbDireccion = NewCombo(Enum.GetValues<SortDirection>());
    private readonly NumericUpDown _numTamano = new() { Minimum = 1, Maximum = 100_000, Value = 1_000, Increment = 100, ThousandsSeparator = true, Width = 90 };
    private readonly Button _btnGenerar = NewButton("Generar");
    private readonly Button _btnCargar = NewButton("Cargar archivo...");
    private readonly Button _btnOrdenar = NewButton("Ordenar");
    private readonly Label _lblOriginal = NewTitle("Lista original");
    private readonly Label _lblOrdenada = NewTitle("Lista ordenada");
    private readonly ListBox _lstOriginal = NewList();
    private readonly ListBox _lstOrdenada = NewList();
    private readonly Label _lblTiempo = NewStat();
    private readonly Label _lblComparaciones = NewStat();
    private readonly Label _lblMovimientos = NewStat();
    private readonly Label _lblCubo = NewStat();
    private readonly Label _lblValidacion = NewStat();

    public MainForm()
    {
        Text = "CubeSort - Estructura de Datos";
        Font = new Font("Segoe UI", 9.5f);
        MinimumSize = new Size(1100, 700);
        StartPosition = FormStartPosition.CenterScreen;
        BuildLayout();
        WireEvents();
        ResetStats();
        _btnOrdenar.Enabled = false;
    }

    private void BuildLayout()
    {
        var barra = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6) };
        barra.Controls.AddRange([NewCaption("Tipo:"), _cmbTipo, NewCaption("Tamaño:"), _numTamano, NewCaption("Escenario:"), _cmbEscenario, _btnGenerar, _btnCargar, NewCaption("Dirección:"), _cmbDireccion, _btnOrdenar]);
        var listas = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Padding = new Padding(6) };
        listas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        listas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        listas.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        listas.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        listas.Controls.Add(_lblOriginal, 0, 0);
        listas.Controls.Add(_lblOrdenada, 1, 0);
        listas.Controls.Add(_lstOriginal, 0, 1);
        listas.Controls.Add(_lstOrdenada, 1, 1);
        var stats = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(6) };
        stats.Controls.AddRange([_lblTiempo, _lblComparaciones, _lblMovimientos, _lblCubo, _lblValidacion]);
        // Pestaña "Ordenar": el control con Dock.Fill se agrega primero para que respete a los demás.
        var tabOrdenar = new TabPage("Ordenar");
        tabOrdenar.Controls.Add(listas);
        tabOrdenar.Controls.Add(stats);
        tabOrdenar.Controls.Add(barra);

        var tabPasos = new TabPage("Paso a paso");
        tabPasos.Controls.Add(new StepByStepView { Dock = DockStyle.Fill });

        var tabGraficas = new TabPage("Gráficas");
        tabGraficas.Controls.Add(new ChartsView { Dock = DockStyle.Fill });

        var tabs = new TabControl { Dock = DockStyle.Fill };
        tabs.TabPages.AddRange([tabOrdenar, tabPasos, tabGraficas]);
        Controls.Add(tabs);
    }

    private static ComboBox NewCombo<TEnum>(TEnum[] values) where TEnum : struct, Enum
    {
        var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };
        foreach (var v in values) combo.Items.Add(v);
        combo.SelectedIndex = 0;
        return combo;
    }

    private static Button NewButton(string text) => new() { Text = text, AutoSize = true, Margin = new Padding(6, 2, 2, 2) };
    private static Label NewCaption(string text) => new() { Text = text, AutoSize = true, Margin = new Padding(10, 7, 2, 0) };
    private static Label NewTitle(string text) => new() { Text = text, AutoSize = true, Font = new Font("Segoe UI", 10f, FontStyle.Bold), Margin = new Padding(3, 3, 3, 6) };
    private static Label NewStat() => new() { AutoSize = true, Margin = new Padding(10, 4, 20, 4), Font = new Font("Segoe UI", 10f) };
    private static ListBox NewList() => new() { Dock = DockStyle.Fill, IntegralHeight = false, HorizontalScrollbar = true, Font = new Font("Consolas", 10f) };
}
