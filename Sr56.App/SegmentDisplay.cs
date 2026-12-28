using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Sr56.Core;

namespace Sr56.App;

/// <summary>The LED display: sign, ten mantissa digits, exponent sign and two exponent digits.</summary>
public sealed class SegmentDisplay : Control
{
    const int MantissaCells = 11, ExponentCells = 3;
    static readonly IBrush Lit = new SolidColorBrush(Color.Parse("#FF3A24"));
    static readonly IBrush Glow = new SolidColorBrush(Color.Parse("#40FF2010"));

    DisplayText _text;

    public DisplayText Text
    {
        get => _text;
        set { if (_text != value) { _text = value; InvalidateVisual(); } }
    }

    // Segments a-g as bits 0-6: top, upper right, lower right, bottom, lower left, upper left, middle.
    static int Segments(char c) => c switch
    {
        '0' => 0x3F, '1' => 0x06, '2' => 0x5B, '3' => 0x4F, '4' => 0x66,
        '5' => 0x6D, '6' => 0x7D, '7' => 0x07, '8' => 0x7F, '9' => 0x6F, '-' => 0x40, _ => 0,
    };

    public override void Render(DrawingContext ctx)
    {
        double cell = Bounds.Width / (MantissaCells + ExponentCells);
        DrawCells(ctx, _text.Mantissa ?? "", MantissaCells, 0, cell);
        DrawCells(ctx, _text.Exponent ?? "", ExponentCells, MantissaCells, cell);
    }

    void DrawCells(DrawingContext ctx, string text, int count, int first, double cell)
    {
        // A decimal point shares the cell of the digit in front of it.
        var cells = new List<(char Ch, bool Dot)>();
        foreach (var c in text)
        {
            if (c != '.') cells.Add((c, false));
            else if (cells.Count == 0) cells.Add((' ', true));
            else cells[^1] = (cells[^1].Ch, true);
        }
        int start = first + count - cells.Count;
        for (int i = 0; i < cells.Count; i++) DrawDigit(ctx, (start + i) * cell, cell, cells[i].Ch, cells[i].Dot);
    }

    void DrawDigit(DrawingContext ctx, double x, double cell, char ch, bool dot)
    {
        double w = cell * 0.54, h = Math.Min(Bounds.Height, w * 2.1);
        double top = (Bounds.Height - h) / 2, left = x + cell * 0.18, mid = top + h / 2, bottom = top + h;
        const double gap = 1.3;
        Point P(double px, double py) => new(left + px + (bottom - py) * 0.10, py); // slanted digits

        (Point, Point)[] lines =
        [
            (P(gap, top), P(w - gap, top)), (P(w, top + gap), P(w, mid - gap)), (P(w, mid + gap), P(w, bottom - gap)),
            (P(gap, bottom), P(w - gap, bottom)), (P(0, mid + gap), P(0, bottom - gap)), (P(0, top + gap), P(0, mid - gap)),
            (P(gap, mid), P(w - gap, mid)),
        ];
        int bits = Segments(ch);
        var dotAt = P(w + cell * 0.2, bottom);
        foreach (var (brush, thick, r) in new[] { (Glow, 6.0, 4.0), (Lit, 2.4, 1.9) })
        {
            var pen = new Pen(brush, thick, lineCap: PenLineCap.Round);
            for (int i = 0; i < 7; i++)
                if ((bits >> i & 1) != 0) ctx.DrawLine(pen, lines[i].Item1, lines[i].Item2);
            if (dot) ctx.DrawEllipse(brush, null, dotAt, r, r);
        }
    }
}
