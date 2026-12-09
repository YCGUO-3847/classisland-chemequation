using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using ChemEquation.Services;

namespace ChemEquation.Views;

/// <summary>
/// 一条方程式的编辑控件：（系数）化学式 + （系数）化学式 ＝ （系数）化学式
/// </summary>
public sealed class EquationRow : UserControl
{
    private readonly WrapPanel _leftPanel = new() { Orientation = Orientation.Horizontal };
    private readonly WrapPanel _rightPanel = new() { Orientation = Orientation.Horizontal };
    private readonly List<TermBox> _leftTerms = [];
    private readonly List<TermBox> _rightTerms = [];
    private readonly TextBlock _result = new() { FontSize = 12, VerticalAlignment = VerticalAlignment.Center };
    private readonly Border _frame;
    private readonly int _index;

    public EquationRow(int index)
    {
        _index = index;

        _frame = new Border
        {
            Background = Palette.Surface,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(12, 10),
            Child = BuildContent()
        };

        Content = _frame;
        AddTerm(_leftTerms, _leftPanel);
        AddTerm(_rightTerms, _rightPanel);
        RefreshPanels();
    }

    /// <summary>
    /// 用户点击“删除本行”时触发。
    /// </summary>
    public event EventHandler? RemoveRequested;

    /// <summary>
    /// 该行是否完全没有填写内容。
    /// </summary>
    public bool IsEmpty =>
        _leftTerms.All(t => t.ToInput().IsEmpty) && _rightTerms.All(t => t.ToInput().IsEmpty);

    public IReadOnlyList<TermInput> Left => _leftTerms.Select(t => t.ToInput()).ToList();

    public IReadOnlyList<TermInput> Right => _rightTerms.Select(t => t.ToInput()).ToList();

    /// <summary>
    /// 刷新行号。
    /// </summary>
    public void SetIndex(int index, bool showIndex)
    {
        if (_index != index)
        {
            // 行号只用于展示，这里不重建控件，直接刷新文字。
        }

        var label = (TextBlock)((StackPanel)_frame.Child!).Children[0];
        label.Text = showIndex ? $"第 {index} 条" : "";
        label.IsVisible = showIndex;
    }

    private StackPanel BuildContent()
    {
        var label = new TextBlock
        {
            Text = $"第 {_index} 条",
            FontSize = 11,
            Foreground = Palette.Subtle
        };

        var equationGrid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,Auto,*"),
            Margin = new Thickness(0, 4, 0, 0)
        };

        var equal = new TextBlock
        {
            Text = "＝",
            FontSize = 20,
            FontWeight = FontWeight.Bold,
            Margin = new Thickness(10, 0),
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = Palette.Accent
        };

        Grid.SetColumn(_leftPanel, 0);
        Grid.SetColumn(equal, 1);
        Grid.SetColumn(_rightPanel, 2);
        equationGrid.Children.Add(_leftPanel);
        equationGrid.Children.Add(equal);
        equationGrid.Children.Add(_rightPanel);

        var actions = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 6,
            Margin = new Thickness(0, 8, 0, 0)
        };

        var addLeft = MakeButton("＋ 反应物");
        addLeft.Click += (_, _) =>
        {
            AddTerm(_leftTerms, _leftPanel);
            RefreshPanels();
        };

        var addRight = MakeButton("＋ 生成物");
        addRight.Click += (_, _) =>
        {
            AddTerm(_rightTerms, _rightPanel);
            RefreshPanels();
        };

        var check = MakeButton("校验本行");
        check.Click += (_, _) => Validate();

        var remove = MakeButton("删除");
        remove.Foreground = Palette.Danger;
        remove.Click += (_, _) => RemoveRequested?.Invoke(this, EventArgs.Empty);

        actions.Children.Add(addLeft);
        actions.Children.Add(addRight);
        actions.Children.Add(check);
        actions.Children.Add(remove);
        actions.Children.Add(_result);

        return new StackPanel
        {
            Spacing = 0,
            Children =
            {
                label,
                equationGrid,
                actions
            }
        };
    }

    private static Button MakeButton(string text) => new()
    {
        Content = text,
        FontSize = 12,
        Foreground = Palette.Text,
        Padding = new Thickness(10, 4),
        Background = Palette.SurfaceAlt,
        BorderThickness = new Thickness(0),
        CornerRadius = new CornerRadius(6)
    };

    private void AddTerm(List<TermBox> terms, WrapPanel panel)
    {
        var term = new TermBox();
        terms.Add(term);
    }

    private void RefreshPanels()
    {
        BuildPanel(_leftPanel, _leftTerms, () =>
        {
            AddTerm(_leftTerms, _leftPanel);
            RefreshPanels();
        });
        BuildPanel(_rightPanel, _rightTerms, () =>
        {
            AddTerm(_rightTerms, _rightPanel);
            RefreshPanels();
        });
    }

    private static void BuildPanel(WrapPanel panel, List<TermBox> terms, Action addAction)
    {
        panel.Children.Clear();
        for (var i = 0; i < terms.Count; i++)
        {
            if (i > 0)
            {
                panel.Children.Add(new TextBlock
                {
                    Text = "+",
                    FontSize = 18,
                    FontWeight = FontWeight.Bold,
                    Margin = new Thickness(6, 0),
                    VerticalAlignment = VerticalAlignment.Center,
                    Foreground = Palette.Subtle
                });
            }

            panel.Children.Add(terms[i]);
        }

        var addButton = new Button
        {
            Content = "＋",
            FontSize = 14,
            Foreground = Palette.Text,
            Padding = new Thickness(8, 2),
            Margin = new Thickness(6, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center,
            Background = Palette.SurfaceAlt,
            BorderThickness = new Thickness(0),
            CornerRadius = new CornerRadius(6)
        };
        ToolTip.SetTip(addButton, "在同一侧再加一项");
        addButton.Click += (_, _) => addAction();
        panel.Children.Add(addButton);
    }

    /// <summary>
    /// 校验本行并刷新提示。空行返回 null。
    /// </summary>
    public CheckResult? Validate()
    {
        if (IsEmpty)
        {
            _result.Text = "";
            _frame.BorderBrush = Palette.Line;
            return null;
        }

        var result = Chemistry.Check(Left, Right);

        _result.Text = result.Message;
        _result.Foreground = result.Ok ? Palette.Success : Palette.Danger;
        _frame.BorderBrush = result.Ok ? Palette.Success : Palette.Danger;

        foreach (var term in _leftTerms.Concat(_rightTerms))
        {
            term.MarkError();
        }

        return result;
    }

    /// <summary>
    /// 清空内容。
    /// </summary>
    public void Clear()
    {
        foreach (var term in _leftTerms.Concat(_rightTerms))
        {
            term.Clear();
        }

        _result.Text = "";
        _frame.BorderBrush = Palette.Line;
    }

    /// <summary>
    /// 单项：括号系数 + 横线化学式。
    /// </summary>
    private sealed class TermBox : StackPanel
    {
        private readonly TextBox _coefficient;
        private readonly TextBox _formula;
        private readonly Border _formulaBorder;

        public TermBox()
        {
            Orientation = Orientation.Horizontal;
            Spacing = 2;
            Margin = new Thickness(0, 2);

            _coefficient = new TextBox
            {
                Width = 40,
                Height = 32,
                FontSize = 15,
                Foreground = Palette.Text,
                TextAlignment = TextAlignment.Center,
                Padding = new Thickness(2, 2),
                VerticalContentAlignment = VerticalAlignment.Center,
                Watermark = "1"
            };
            ToolTip.SetTip(_coefficient, "系数，留空表示 1");

            _formula = new TextBox
            {
                Width = 96,
                Height = 32,
                FontSize = 15,
                Foreground = Palette.Text,
                Padding = new Thickness(4, 2),
                VerticalContentAlignment = VerticalAlignment.Center,
                Watermark = "化学式",
                BorderThickness = new Thickness(0),
                Background = Brushes.Transparent
            };
            ToolTip.SetTip(_formula, "如 H2O、Ca(OH)2、Fe2(SO4)3");

            _formulaBorder = new Border
            {
                BorderBrush = Palette.Accent,
                BorderThickness = new Thickness(0, 0, 0, 2),
                Child = _formula,
                Margin = new Thickness(2, 0, 0, 0)
            };

            Children.Add(new TextBlock
            {
                Text = "(",
                FontSize = 20,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = Palette.Subtle
            });
            Children.Add(_coefficient);
            Children.Add(new TextBlock
            {
                Text = ")",
                FontSize = 20,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = Palette.Subtle
            });
            Children.Add(_formulaBorder);
        }

        public TermInput ToInput() => new()
        {
            Coefficient = _coefficient.Text ?? "",
            Formula = _formula.Text ?? ""
        };

        public void MarkError()
        {
            var input = ToInput();
            if (string.IsNullOrWhiteSpace(input.Formula))
            {
                _formulaBorder.BorderBrush = Palette.Line;
                return;
            }

            _formulaBorder.BorderBrush = Chemistry.TryParseFormula(input.Formula, out _, out _)
                ? Palette.Accent
                : Palette.Danger;
        }

        public void Clear()
        {
            _coefficient.Text = "";
            _formula.Text = "";
            _formulaBorder.BorderBrush = Palette.Accent;
        }
    }
}
