using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;
using ChemEquation.Services;

namespace ChemEquation.Views;

/// <summary>
/// 方程式主窗口：方程式编辑、校验、小键盘、化合价与元素周期表入口。
/// </summary>
public sealed class ChemWindow : Window
{
    private readonly StackPanel _rowsPanel = new() { Spacing = 10, Margin = new Thickness(14) };
    private readonly TextBlock _status = new()
    {
        FontSize = 12,
        VerticalAlignment = VerticalAlignment.Center,
        Foreground = Palette.Subtle
    };

    private TextBox? _lastFocused;
    private int _rowCount;
    private bool _capsLock = true;
    private Button? _capsButton;

    /// <summary>
    /// 字母键当前是否按大写输入。
    /// </summary>
    public bool CapsLock => _capsLock;

    private void ToggleCaps() => _capsLock = !_capsLock;

    private void UpdateCapsButton()
    {
        if (_capsButton is null)
        {
            return;
        }

        _capsButton.Content = _capsLock ? "大写" : "小写";
        _capsButton.Background = _capsLock ? Palette.Accent : Palette.SurfaceAlt;
    }

    private Button MakeMarkButton(string text, string tip)
    {
        var button = new Button
        {
            Content = text,
            FontSize = 15,
            Height = 34,
            Margin = new Thickness(3, 0),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            Foreground = Palette.Text,
            Background = Palette.SurfaceAlt,
            BorderThickness = new Thickness(0),
            CornerRadius = new CornerRadius(6)
        };
        ToolTip.SetTip(button, tip);
        button.Click += (_, _) => button.FindAncestorOfType<ChemWindow>()?.InsertText(text);
        return button;
    }

    public ChemWindow()
    {
        Title = "化学方程式";
        Width = 1020;
        Height = 720;
        MinWidth = 780;
        MinHeight = 520;
        Background = Palette.SurfaceAlt;
        RequestedThemeVariant = ThemeVariant.Dark;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        Content = BuildContent();

        AddHandler(InputElement.GotFocusEvent, OnGotFocus, RoutingStrategies.Bubble, true);
        Closing += OnClosing;

        AddRow();
        AddRow();
    }

    /// <summary>
    /// 应用退出时置为 true，允许真正关闭窗口。
    /// </summary>
    public bool AllowClose { get; set; }

    private void OnClosing(object? sender, WindowClosingEventArgs e)
    {
        if (AllowClose)
        {
            return;
        }

        // 关闭按钮只是隐藏，下次打开保留已输入的内容。
        e.Cancel = true;
        Hide();
    }

    private Control BuildContent()
    {
        var root = new Grid
        {
            RowDefinitions = new RowDefinitions("Auto,*,Auto")
        };

        var header = new Border
        {
            Background = Palette.Surface,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(0, 0, 0, 1),
            Padding = new Thickness(16, 10),
            Child = BuildHeader()
        };
        Grid.SetRow(header, 0);

        var body = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,360")
        };

        var scroll = new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Content = _rowsPanel
        };
        Grid.SetColumn(scroll, 0);

        var side = new Border
        {
            Background = Palette.Surface,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1, 0, 0, 0),
            Padding = new Thickness(10),
            Child = BuildSidePanel()
        };
        Grid.SetColumn(side, 1);

        body.Children.Add(scroll);
        body.Children.Add(side);
        Grid.SetRow(body, 1);

        var footer = new Border
        {
            Background = Palette.Surface,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(0, 1, 0, 0),
            Padding = new Thickness(16, 6),
            Child = _status
        };
        Grid.SetRow(footer, 2);

        root.Children.Add(header);
        root.Children.Add(body);
        root.Children.Add(footer);
        return root;
    }

    private Control BuildHeader()
    {
        var title = new TextBlock
        {
            Text = "化学方程式",
            FontSize = 18,
            FontWeight = FontWeight.Bold,
            Foreground = Palette.Text,
            VerticalAlignment = VerticalAlignment.Center
        };

        var subtitle = new TextBlock
        {
            Text = "在括号里填系数，横线上填化学式",
            FontSize = 11,
            Foreground = Palette.Subtle,
            Margin = new Thickness(10, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center
        };

        var add = MakeToolButton("＋ 添加方程式");
        add.Click += (_, _) => AddRow();

        var checkAll = MakeToolButton("✓ 校验全部");
        checkAll.Click += (_, _) => ValidateAll();

        var clearAll = MakeToolButton("清空全部");
        clearAll.Click += (_, _) => ClearAll();

        return new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            Children =
            {
                title,
                subtitle,
                new Border { Width = 12 },
                add,
                checkAll,
                clearAll
            }
        };
    }

    private static Button MakeToolButton(string text) => new()
    {
        Content = text,
        FontSize = 12,
        Foreground = Palette.Text,
        Padding = new Thickness(12, 5),
        Background = Palette.SurfaceAlt,
        BorderThickness = new Thickness(0),
        CornerRadius = new CornerRadius(6),
        VerticalAlignment = VerticalAlignment.Center
    };

    private Control BuildSidePanel()
    {
        var tabs = new TabControl
        {
            Padding = new Thickness(0),
            Margin = new Thickness(0, 6, 0, 0),
            Items =
            {
                new TabItem { Header = "小键盘", Content = BuildKeypad() },
                new TabItem { Header = "化合价", Content = BuildValences() }
            }
        };

        var periodic = MakeToolButton("元素周期表");
        periodic.HorizontalAlignment = HorizontalAlignment.Stretch;
        periodic.Margin = new Thickness(0, 8, 0, 0);
        periodic.Click += (_, _) => WindowManager.ShowPeriodicTable();

        var toggleLauncher = MakeToolButton("显示 / 隐藏桌面小窗");
        toggleLauncher.HorizontalAlignment = HorizontalAlignment.Stretch;
        toggleLauncher.Margin = new Thickness(0, 6, 0, 0);
        toggleLauncher.Click += (_, _) => WindowManager.ToggleLauncher();

        return new DockPanel
        {
            LastChildFill = true,
            Children =
            {
                new StackPanel
                {
                    Children = { periodic, toggleLauncher }
                }.DockBottom(),
                tabs
            }
        };
    }

    private Control BuildKeypad()
    {
        var digitGrid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,*,*,*"),
            RowDefinitions = new RowDefinitions("Auto,Auto,Auto,Auto"),
            Margin = new Thickness(4, 6, 4, 0)
        };

        string[,] keys =
        {
            { "7", "8", "9", "⌫" },
            { "4", "5", "6", "(" },
            { "1", "2", "3", ")" },
            { "0", "+", "＝", "清空" }
        };

        for (var row = 0; row < 4; row++)
        {
            for (var column = 0; column < 4; column++)
            {
                var text = keys[row, column];
                var button = new Button
                {
                    Content = text,
                    FontSize = 14,
                    Foreground = Palette.Text,
                    Height = 38,
                    Margin = new Thickness(3),
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    VerticalContentAlignment = VerticalAlignment.Center,
                    Background = Palette.SurfaceAlt,
                    BorderThickness = new Thickness(0),
                    CornerRadius = new CornerRadius(6)
                };

                button.Click += (_, _) =>
                {
                    var window = button.FindAncestorOfType<ChemWindow>();
                    if (window is null)
                    {
                        return;
                    }

                    switch (text)
                    {
                        case "⌫":
                            window.Backspace();
                            break;
                        case "清空":
                            window.ClearFocused();
                            break;
                        case "＝":
                            window.InsertText("=");
                            break;
                        default:
                            window.InsertText(text);
                            break;
                    }
                };

                Grid.SetRow(button, row);
                Grid.SetColumn(button, column);
                digitGrid.Children.Add(button);
            }
        }

        var letters = new WrapPanel { Margin = new Thickness(4, 8, 4, 0) };
        for (var c = 'A'; c <= 'Z'; c++)
        {
            var letter = c.ToString();
            var button = new Button
            {
                Content = letter,
                Width = 34,
                Height = 30,
                Margin = new Thickness(2),
                FontSize = 12,
                Foreground = Palette.Text,
                HorizontalContentAlignment = HorizontalAlignment.Center,
                VerticalContentAlignment = VerticalAlignment.Center,
                Background = Palette.Surface,
                BorderBrush = Palette.Line,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(5)
            };
            button.Click += (_, _) =>
            {
                var window = button.FindAncestorOfType<ChemWindow>();
                if (window is null)
                {
                    return;
                }

                window.InsertText(window.CapsLock ? letter : letter.ToLowerInvariant());
            };
            letters.Children.Add(button);
        }

        // 大写锁定 / 气体 / 沉淀
        var markRow = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,*,*"),
            Margin = new Thickness(4, 8, 4, 0)
        };

        _capsButton = new Button
        {
            Content = "大写",
            FontSize = 12,
            Height = 34,
            Margin = new Thickness(3, 0),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            Foreground = Palette.Text,
            Background = Palette.Accent,
            BorderThickness = new Thickness(0),
            CornerRadius = new CornerRadius(6)
        };
        ToolTip.SetTip(_capsButton, "切换字母大小写：大写锁定为 ON 时输入 A–Z，OFF 时输入 a–z");
        _capsButton.Click += (_, _) =>
        {
            ToggleCaps();
            UpdateCapsButton();
        };

        var upArrow = MakeMarkButton("↑", "表示生成物为气体（反应物中不能有气体），只能标在生成物上");
        var downArrow = MakeMarkButton("↓", "表示生成物为沉淀/固体（反应物中不能有固体），只能标在生成物上");

        Grid.SetColumn(_capsButton, 0);
        Grid.SetColumn(upArrow, 1);
        Grid.SetColumn(downArrow, 2);
        markRow.Children.Add(_capsButton);
        markRow.Children.Add(upArrow);
        markRow.Children.Add(downArrow);

        var scroll = new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Content = new StackPanel
            {
                Children =
                {
                    new TextBlock
                    {
                        Text = "点按钮会输入到最近一次点击的输入框里。↑ ↓ 只能标在生成物上。",
                        FontSize = 11,
                        Foreground = Palette.Subtle,
                        Margin = new Thickness(4, 4, 4, 0),
                        TextWrapping = TextWrapping.Wrap
                    },
                    digitGrid,
                    letters,
                    markRow
                }
            }
        };

        return scroll;
    }

    private static Control BuildValences()
    {
        var panel = new StackPanel { Spacing = 2, Margin = new Thickness(4, 6, 4, 0) };

        panel.Children.Add(SectionTitle("常见元素"));
        foreach (var entry in ValenceTable.CommonValences)
        {
            panel.Children.Add(ValenceRow(entry));
        }

        panel.Children.Add(SectionTitle("常见离子"));
        foreach (var entry in ValenceTable.CommonIons)
        {
            panel.Children.Add(ValenceRow(entry));
        }

        return new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Content = panel
        };
    }

    private static TextBlock SectionTitle(string text) => new()
    {
        Text = text,
        FontSize = 12,
        FontWeight = FontWeight.Bold,
        Foreground = Palette.Accent,
        Margin = new Thickness(2, 10, 2, 4)
    };

    private static Control ValenceRow(ValenceEntry entry)
    {
        var grid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("64,120,*"),
            Margin = new Thickness(2, 1)
        };

        var name = new TextBlock { Text = entry.Name, FontSize = 12, FontWeight = FontWeight.Bold, Foreground = Palette.Text };
        var valence = new TextBlock { Text = entry.Valence, FontSize = 12, Foreground = Palette.Accent };
        var note = new TextBlock
        {
            Text = entry.Note,
            FontSize = 10,
            Foreground = Palette.Subtle,
            TextWrapping = TextWrapping.Wrap
        };

        Grid.SetColumn(valence, 1);
        Grid.SetColumn(note, 2);
        grid.Children.Add(name);
        grid.Children.Add(valence);
        grid.Children.Add(note);
        return grid;
    }

    private void OnGotFocus(object? sender, GotFocusEventArgs e)
    {
        if (e.Source is TextBox box)
        {
            _lastFocused = box;
        }
    }

    /// <summary>
    /// 向最近一次获得焦点的输入框插入文本。
    /// </summary>
    public void InsertText(string text)
    {
        var box = _lastFocused;
        if (box is null)
        {
            _status.Text = "请先点击一个系数或化学式输入框。";
            return;
        }

        var current = box.Text ?? "";
        var caret = Math.Clamp(box.CaretIndex, 0, current.Length);
        box.Text = current.Insert(caret, text);
        box.CaretIndex = caret + text.Length;
        box.Focus();
    }

    /// <summary>
    /// 删除光标前的一个字符。
    /// </summary>
    public void Backspace()
    {
        var box = _lastFocused;
        if (box is null)
        {
            return;
        }

        var current = box.Text ?? "";
        var caret = Math.Clamp(box.CaretIndex, 0, current.Length);
        if (caret == 0)
        {
            return;
        }

        box.Text = current.Remove(caret - 1, 1);
        box.CaretIndex = caret - 1;
        box.Focus();
    }

    /// <summary>
    /// 清空当前输入框。
    /// </summary>
    public void ClearFocused()
    {
        if (_lastFocused is null)
        {
            return;
        }

        _lastFocused.Text = "";
        _lastFocused.Focus();
    }

    private void AddRow()
    {
        var row = new EquationRow(++_rowCount);
        row.RemoveRequested += (_, _) =>
        {
            _rowsPanel.Children.Remove(row);
            RefreshIndexes();
        };
        _rowsPanel.Children.Add(row);
        RefreshIndexes();
    }

    private void RefreshIndexes()
    {
        var rows = _rowsPanel.Children.OfType<EquationRow>().ToList();
        for (var i = 0; i < rows.Count; i++)
        {
            rows[i].SetIndex(i + 1, rows.Count > 1);
        }

        _rowCount = rows.Count;
    }

    private void ValidateAll()
    {
        var rows = _rowsPanel.Children.OfType<EquationRow>().ToList();
        var checkedCount = 0;
        var okCount = 0;

        foreach (var row in rows)
        {
            var result = row.Validate();
            if (result is null)
            {
                continue;
            }

            checkedCount++;
            if (result.Ok)
            {
                okCount++;
            }
        }

        if (checkedCount == 0)
        {
            _status.Text = "还没有填写任何方程式。";
            _status.Foreground = Palette.Subtle;
            return;
        }

        _status.Text = okCount == checkedCount
            ? $"全部 {checkedCount} 条方程式已配平 ✓"
            : $"共校验 {checkedCount} 条，其中 {okCount} 条已配平，{checkedCount - okCount} 条有问题";
        _status.Foreground = okCount == checkedCount ? Palette.Success : Palette.Danger;
    }

    private void ClearAll()
    {
        foreach (var row in _rowsPanel.Children.OfType<EquationRow>())
        {
            row.Clear();
        }

        _status.Text = "已清空。";
        _status.Foreground = Palette.Subtle;
    }
}

internal static class DockHelper
{
    public static Control DockBottom(this Control control)
    {
        DockPanel.SetDock(control, Dock.Bottom);
        return control;
    }
}
