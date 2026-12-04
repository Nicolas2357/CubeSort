namespace CubeSort.WinForms;

/// <summary>Fábrica de controles con el mismo estilo en todas las pestañas.</summary>
internal static class Ui
{
    public static ComboBox Combo<TEnum>(TEnum[] values, int width = 110) where TEnum : struct, Enum
    {
        var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = width };
        foreach (var v in values) combo.Items.Add(v);
        combo.SelectedIndex = 0;
        return combo;
    }

    public static Button Button(string text) =>
        new() { Text = text, AutoSize = true, Margin = new Padding(6, 2, 2, 2) };

    public static Label Caption(string text) =>
        new() { Text = text, AutoSize = true, Margin = new Padding(10, 7, 2, 0) };
}