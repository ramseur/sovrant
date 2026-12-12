using Avalonia;
using Avalonia.Controls;

namespace Sovrant.Desktop.Controls;

/// <summary>
/// Phase 153 - lays children out in as many equal-width columns as fit at <see cref="MinItemWidth"/> (the Desktop twin of
/// the Web gallery's <c>repeat(auto-fill, minmax(..))</c> grid), so cards fill the row instead of leaving a ragged edge.
/// </summary>
public sealed class AutoGridPanel : Panel
{
    public static readonly StyledProperty<double> MinItemWidthProperty =
        AvaloniaProperty.Register<AutoGridPanel, double>(nameof(MinItemWidth), 300);

    public static readonly StyledProperty<double> SpacingProperty =
        AvaloniaProperty.Register<AutoGridPanel, double>(nameof(Spacing), 12);

    static AutoGridPanel()
    {
        AffectsMeasure<AutoGridPanel>(MinItemWidthProperty, SpacingProperty);
    }

    public double MinItemWidth { get => GetValue(MinItemWidthProperty); set => SetValue(MinItemWidthProperty, value); }
    public double Spacing { get => GetValue(SpacingProperty); set => SetValue(SpacingProperty, value); }

    private (int Columns, double ItemWidth) Columns(double available)
    {
        if (double.IsInfinity(available) || available <= 0) return (1, MinItemWidth);
        var cols = Math.Max(1, (int)Math.Floor((available + Spacing) / (MinItemWidth + Spacing)));
        return (cols, (available - (cols - 1) * Spacing) / cols);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var (cols, width) = Columns(availableSize.Width);
        double total = 0, rowHeight = 0;
        var col = 0;
        var rows = 0;
        foreach (var child in Children)
        {
            if (!child.IsVisible) continue;
            child.Measure(new Size(width, double.PositiveInfinity));
            rowHeight = Math.Max(rowHeight, child.DesiredSize.Height);
            if (++col == cols) { total += rowHeight; rows++; rowHeight = 0; col = 0; }
        }
        if (col > 0) { total += rowHeight; rows++; }
        if (rows > 1) total += (rows - 1) * Spacing;
        return new Size(double.IsInfinity(availableSize.Width) ? width : availableSize.Width, total);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var (cols, width) = Columns(finalSize.Width);
        var visible = Children.Where(c => c.IsVisible).ToList();
        double y = 0;
        for (var i = 0; i < visible.Count; i += cols)
        {
            var row = visible.Skip(i).Take(cols).ToList();
            var h = row.Max(c => c.DesiredSize.Height);
            for (var j = 0; j < row.Count; j++)
                row[j].Arrange(new Rect(j * (width + Spacing), y, width, h));
            y += h + Spacing;
        }
        return finalSize;
    }
}
