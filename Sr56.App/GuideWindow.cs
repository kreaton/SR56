using System.Text.RegularExpressions;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using Avalonia.Platform;

namespace Sr56.App;

/// <summary>Shows HOWTO.md. Handles only the Markdown used there: headings, paragraphs, lists, tables, code, bold.</summary>
public sealed partial class GuideWindow : Window
{
    static readonly FontFamily Mono = new("Cascadia Mono, Consolas, Menlo, DejaVu Sans Mono, monospace");
    static readonly IBrush Line = new SolidColorBrush(Color.Parse("#50565F"));
    static readonly IBrush Accent = new SolidColorBrush(Color.Parse("#FFC05A"));

    [GeneratedRegex(@"\*\*(.+?)\*\*|`(.+?)`")]
    private static partial Regex InlineMarks();

    public GuideWindow()
    {
        Title = "SR-56 how-to guide";
        Width = 780;
        Height = 800;
        Background = new SolidColorBrush(Color.Parse("#24272D"));
        var body = new StackPanel { Margin = new(28, 20), Spacing = 10, MaxWidth = 760 };
        using var reader = new StreamReader(AssetLoader.Open(new Uri("avares://Sr56/HOWTO.md")));
        Render(reader.ReadToEnd().ReplaceLineEndings("\n").Split('\n'), body);
        Content = new ScrollViewer { Content = body };
    }

    static void Render(string[] lines, StackPanel body)
    {
        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            if (line.Length == 0) continue;
            if (line.StartsWith('#'))
            {
                int level = line.TakeWhile(c => c == '#').Count();
                body.Children.Add(new SelectableTextBlock
                {
                    Text = line[level..].Trim(), FontSize = level switch { 1 => 26, 2 => 20, _ => 16 },
                    FontWeight = FontWeight.SemiBold, Foreground = Accent, Margin = new(0, level == 1 ? 0 : 14, 0, 0),
                });
            }
            else if (line.StartsWith("```"))
            {
                var code = new List<string>();
                while (++i < lines.Length && !lines[i].StartsWith("```")) code.Add(lines[i]);
                body.Children.Add(new Border
                {
                    Background = new SolidColorBrush(Color.Parse("#181A1F")), Padding = new(12, 8), CornerRadius = new(4),
                    Child = new SelectableTextBlock { Text = string.Join('\n', code), FontFamily = Mono, FontSize = 13 },
                });
            }
            else if (line.StartsWith('|'))
            {
                int start = i;
                while (i + 1 < lines.Length && lines[i + 1].StartsWith('|')) i++;
                body.Children.Add(Table(lines[start..(i + 1)]));
            }
            else
            {
                bool bullet = line.StartsWith("- ");
                body.Children.Add(Paragraph(bullet ? "•  " + line[2..] : line, bullet ? 14 : 0));
            }
        }
    }

    static SelectableTextBlock Paragraph(string text, double indent = 0)
    {
        var block = new SelectableTextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 14, LineHeight = 21, Margin = new(indent, 0, 0, 0) };
        int at = 0;
        foreach (Match m in InlineMarks().Matches(text))
        {
            block.Inlines!.Add(new Run(text[at..m.Index]));
            block.Inlines.Add(m.Groups[1].Success
                ? new Run(m.Groups[1].Value) { FontWeight = FontWeight.Bold }
                : new Run(m.Groups[2].Value) { FontFamily = Mono, Foreground = Accent });
            at = m.Index + m.Length;
        }
        block.Inlines!.Add(new Run(text[at..]));
        return block;
    }

    static Grid Table(string[] rows)
    {
        // "\|" is a literal bar inside a cell.
        var cells = rows.Where((_, n) => n != 1)
            .Select(r => r.Replace(@"\|", "\u0001").Trim('|').Split('|').Select(c => c.Trim().Replace('\u0001', '|')).ToArray()).ToArray();
        int columns = cells[0].Length;
        var grid = new Grid { ColumnDefinitions = new(string.Join(',', Enumerable.Repeat("Auto", columns - 1).Append("*"))) };
        for (int r = 0; r < cells.Length; r++)
        {
            grid.RowDefinitions.Add(new(GridLength.Auto));
            for (int c = 0; c < columns; c++)
            {
                var text = Paragraph(r == 0 ? $"**{cells[r][c]}**" : cells[r][c]);
                if (c < columns - 1) text.MaxWidth = 230;
                var cell = new Border { Child = text, Padding = new(0, 4, 18, 4), BorderBrush = Line, BorderThickness = new(0, 0, 0, 1) };
                Grid.SetRow(cell, r);
                Grid.SetColumn(cell, c);
                grid.Children.Add(cell);
            }
        }
        return grid;
    }
}
