using CubeSort.Core;

namespace CubeSort.WinForms;

/// <summary>Dibuja la entrada, el cubo (planos, bloques y claves) y la salida de un paso.</summary>
internal sealed class CubeView : Panel
{
    private const int CellH = 26;
    private const int Gap = 4;
    private const int Pad = 12;
    private const int RowLabelW = 28;

    private static readonly Font CellFont = new("Consolas", 9.5f);
    private static readonly Font TitleFont = new("Segoe UI", 9.5f, FontStyle.Bold);
    private static readonly Font SmallFont = new("Segoe UI", 8.5f);

    private static readonly Color Compare = Color.Gold;
    private static readonly Color Insert = Color.LightGreen;
    private static readonly Color Split = Color.Firebrick;
    private static readonly Color Copy = Color.LightSkyBlue;
    private static readonly Color Current = Color.Orange;

    private SortTrace? _trace;
    private CubeStep? _step;
    private int _cellW = 40;

    public CubeView()
    {
        DoubleBuffered = true;
        AutoScroll = true;
        ResizeRedraw = true;
        BackColor = Color.White;
    }

    public void Display(SortTrace? trace, CubeStep? step)
    {
        if (!ReferenceEquals(trace, _trace))
        {
            _trace = trace;
            _cellW = MeasureCellWidth();
        }
        _step = step;
        Invalidate();
    }

    protected override void OnScroll(ScrollEventArgs se)
    {
        base.OnScroll(se);
        Invalidate();
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.TranslateTransform(AutoScrollPosition.X, AutoScrollPosition.Y);

        if (_trace is null || _step is null)
        {
            TextRenderer.DrawText(g, "Genera o escribe datos y pulsa Preparar.", TitleFont, new Point(Pad, Pad), Color.Gray);
            return;
        }

        CubeStep step = _step;
        int width = Math.Max(ClientSize.Width - 2 * Pad, _cellW * 4);
        int y = Pad;

        y = DrawLegend(g, y);

        y = DrawTitle(g, "Entrada", y);
        y = DrawStrip(g, _trace.Input, y, width,
            i => i == step.InputIndex ? Current : i < step.InputIndex ? Color.WhiteSmoke : Color.White,
            i => i < step.InputIndex ? Color.Gray : Color.Black);

        y = DrawTitle(g, $"Cubo (lado {_trace.CubeSide}): eje Z = planos, eje Y = bloques, eje X = claves", y);
        y = DrawCube(g, step, y, width);

        string[] salida = new string[_trace.Output.Length];
        for (int i = 0; i < salida.Length; i++) salida[i] = i < step.OutputCount ? _trace.Output[i] : "";
        y = DrawTitle(g, "Salida", y);
        y = DrawStrip(g, salida, y, width,
            i => step.Kind == CubeStepKind.Copiar && i == step.OutputCount - 1 ? Copy
               : i < step.OutputCount ? Color.Honeydew : Color.White,
            _ => Color.Black);

        var size = new Size(0, y + Pad);
        if (AutoScrollMinSize != size) AutoScrollMinSize = size;
    }

    private int DrawCube(Graphics g, CubeStep step, int y, int width)
    {
        string[][][] cube = step.Cube;
        if (cube.Length == 0)
        {
            TextRenderer.DrawText(g, "(vacío)", SmallFont, new Point(Pad, y), Color.Gray);
            return y + 28;
        }

        int side = _trace!.CubeSide;
        int planeW = RowLabelW + (side + 1) * _cellW + 16;
        int perRow = Math.Max(1, (width + 10) / (planeW + 10));

        for (int start = 0; start < cube.Length; start += perRow)
        {
            int rowH = 0;
            for (int z = start; z < Math.Min(cube.Length, start + perRow); z++)
            {
                int px = Pad + (z - start) * (planeW + 10);
                rowH = Math.Max(rowH, DrawPlane(g, step, z, px, y, planeW, side));
            }
            y += rowH + 10;
        }
        return y + 6;
    }

    private int DrawPlane(Graphics g, CubeStep step, int z, int px, int py, int planeW, int side)
    {
        string[][] blocks = step.Cube[z];
        int h = 24 + Math.Max(1, blocks.Length) * (CellH + Gap) + 6;
        bool planeSplit = step.Kind == CubeStepKind.DividirPlano && (z == step.Plane || z == step.Plane + 1);

        var rect = new Rectangle(px, py, planeW, h);
        using (var back = new SolidBrush(planeSplit ? Color.MistyRose : Color.FromArgb(244, 246, 250)))
        {
            g.FillRectangle(back, rect);
        }
        using (var border = new Pen(planeSplit ? Split : Color.Silver, planeSplit ? 3 : 1))
        {
            g.DrawRectangle(border, rect);
        }
        TextRenderer.DrawText(g, $"Plano {z}", TitleFont, new Point(px + 6, py + 4), Color.DimGray);

        for (int b = 0; b < blocks.Length; b++)
        {
            int ry = py + 24 + b * (CellH + Gap);
            int cx = px + 8 + RowLabelW;
            TextRenderer.DrawText(g, $"B{b}", SmallFont, new Rectangle(px + 4, ry, RowLabelW, CellH), Color.Gray,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);

            int slots = Math.Max(side, blocks[b].Length);
            for (int k = 0; k < slots; k++)
            {
                var cell = new Rectangle(cx + k * _cellW, ry, _cellW - 2, CellH);
                if (k < blocks[b].Length)
                {
                    Color fill = CellColor(step, z, b, k, overflow: k >= side);
                    DrawCell(g, cell, blocks[b][k], fill, Color.Black);
                }
                else
                {
                    using var dashed = new Pen(Color.Gainsboro) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };
                    g.DrawRectangle(dashed, cell);
                }
            }

            bool blockSplit = step.Kind == CubeStepKind.DividirBloque && z == step.Plane
                && (b == step.Block || b == step.Block + 1);
            if (blockSplit)
            {
                using var pen = new Pen(Split, 3);
                g.DrawRectangle(pen, new Rectangle(cx - 3, ry - 2, slots * _cellW + 3, CellH + 4));
            }
        }
        return h;
    }

    private static Color CellColor(CubeStep step, int z, int b, int k, bool overflow)
    {
        bool here = z == step.Plane && b == step.Block && k == step.Key;
        if (here)
        {
            switch (step.Kind)
            {
                case CubeStepKind.CompararFinal:
                case CubeStepKind.CompararInicio:
                case CubeStepKind.BuscarPlano:
                case CubeStepKind.BuscarBloque:
                case CubeStepKind.BuscarPosicion:
                    return Compare;
                case CubeStepKind.Insertar:
                    return Insert;
                case CubeStepKind.Copiar:
                    return Copy;
            }
        }
        return overflow ? Color.MistyRose : Color.White;
    }

    private int DrawStrip(Graphics g, string[] values, int y, int width, Func<int, Color> fill, Func<int, Color> text)
    {
        int perLine = Math.Max(1, width / _cellW);
        for (int i = 0; i < values.Length; i++)
        {
            var cell = new Rectangle(Pad + (i % perLine) * _cellW, y + (i / perLine) * (CellH + Gap), _cellW - 2, CellH);
            DrawCell(g, cell, values[i], fill(i), text(i));
        }
        int lines = Math.Max(1, (values.Length + perLine - 1) / perLine);
        return y + lines * (CellH + Gap) + 10;
    }

    private static void DrawCell(Graphics g, Rectangle cell, string value, Color fill, Color text)
    {
        using (var brush = new SolidBrush(fill)) g.FillRectangle(brush, cell);
        g.DrawRectangle(Pens.DarkGray, cell);
        TextRenderer.DrawText(g, value, CellFont, cell, text,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }

    private static int DrawTitle(Graphics g, string text, int y)
    {
        TextRenderer.DrawText(g, text, TitleFont, new Point(Pad, y), Color.FromArgb(40, 40, 40));
        return y + 22;
    }

    private static int DrawLegend(Graphics g, int y)
    {
        (Color Color, string Text)[] items =
        [
            (Current, "Elemento actual"), (Compare, "Comparación"), (Insert, "Inserción"),
            (Split, "División"), (Copy, "Copia a la salida")
        ];

        int x = Pad;
        foreach (var (color, text) in items)
        {
            using (var brush = new SolidBrush(color)) g.FillRectangle(brush, x, y + 3, 14, 14);
            g.DrawRectangle(Pens.DarkGray, x, y + 3, 14, 14);
            TextRenderer.DrawText(g, text, SmallFont, new Point(x + 18, y + 2), Color.DimGray);
            x += 22 + TextRenderer.MeasureText(text, SmallFont).Width + 12;
        }
        return y + 30;
    }

    private int MeasureCellWidth()
    {
        if (_trace is null) return 40;
        int max = 0;
        foreach (string s in _trace.Input) max = Math.Max(max, TextRenderer.MeasureText(s, CellFont).Width);
        return Math.Max(34, max + 10);
    }
}