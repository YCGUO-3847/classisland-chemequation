using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using ChemEquation.Services;

namespace ChemEquation.Views;

/// <summary>
/// 元素周期表窗口，仅用于查阅。
/// </summary>
public sealed class PeriodicTableWindow : Window
{
    private readonly TextBlock _detail = new()
    {
        FontSize = 14,
        TextWrapping = TextWrapping.Wrap,
        Foreground = Palette.Text
    };

    public PeriodicTableWindow()
    {
        Title = "元素周期表";
        Width = 940;
        Height = 580;
        MinWidth = 820;
        MinHeight = 480;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = Palette.SurfaceAlt;
        RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;

        Content = BuildContent();
    }

    private Control BuildContent()
    {
        var table = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions(string.Join(",", Enumerable.Repeat("Auto", 18))),
            RowDefinitions = new RowDefinitions("Auto,Auto,Auto,Auto,Auto,Auto,Auto,12,Auto,Auto"),
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(12)
        };

        foreach (var element in PeriodicTable.All)
        {
            var (row, column) = Locate(element);
            var cell = CreateCell(element);
            Grid.SetRow(cell, row);
            Grid.SetColumn(cell, column);
            table.Children.Add(cell);
        }

        _detail.Text = "点击任意元素查看详情。";
        var detailBorder = new Border
        {
            Background = Palette.Surface,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(14, 10),
            Margin = new Thickness(12, 0, 12, 12),
            Child = _detail
        };

        var hint = new TextBlock
        {
            Text = "本表仅用于查阅。输入化学式时请使用右侧小键盘。",
            FontSize = 11,
            Foreground = Palette.Subtle,
            Margin = new Thickness(14, 0, 0, 4)
        };

        var panel = new DockPanel { LastChildFill = true };
        DockPanel.SetDock(detailBorder, Dock.Bottom);
        DockPanel.SetDock(hint, Dock.Bottom);
        panel.Children.Add(detailBorder);
        panel.Children.Add(hint);
        panel.Children.Add(new ScrollViewer
        {
            HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
            Content = table
        });
        return panel;
    }

    private static (int Row, int Column) Locate(Element element)
    {
        if (element.Block)
        {
            // 镧系放在第 8 行，锕系放在第 9 行，从第 3 列开始。
            var isActinide = element.Z >= 89;
            var offset = isActinide ? element.Z - 89 : element.Z - 57;
            return (isActinide ? 9 : 8, 2 + offset);
        }

        return (element.Period - 1, element.Group - 1);
    }

    private Control CreateCell(Element element)
    {
        var symbol = new TextBlock
        {
            Text = element.Symbol,
            FontSize = 13,
            FontWeight = FontWeight.Bold,
            HorizontalAlignment = HorizontalAlignment.Center,
            Foreground = Palette.Text
        };

        var number = new TextBlock
        {
            Text = element.Z.ToString(),
            FontSize = 8,
            HorizontalAlignment = HorizontalAlignment.Center,
            Foreground = Palette.Subtle
        };

        var name = new TextBlock
        {
            Text = element.DisplayName,
            FontSize = 9,
            HorizontalAlignment = HorizontalAlignment.Center,
            Foreground = Palette.Subtle
        };

        var button = new Button
        {
            Width = 46,
            Height = 46,
            Margin = new Thickness(1),
            Padding = new Thickness(0),
            Background = Palette.Surface,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(6),
            Content = new StackPanel
            {
                Spacing = 0,
                VerticalAlignment = VerticalAlignment.Center,
                Children = { number, symbol, name }
            }
        };

        ToolTip.SetTip(button, $"{element.DisplayName} {element.Symbol}（{element.Z}）：相对原子质量 {element.Mass}");
        button.Click += (_, _) => ShowDetail(element);
        return button;
    }

    private void ShowDetail(Element element)
    {
        var block = element.Block ? "镧系/锕系" : $"{element.Period} 周期，第 {element.Group} 族";
        _detail.Text = $"{element.Symbol}　{element.DisplayName}\n" +
                       $"原子序数：{element.Z}　　相对原子质量：{element.Mass}\n" +
                       $"位置：{block}";
    }
}
