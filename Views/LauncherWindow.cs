using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;

namespace ChemEquation.Views;

/// <summary>
/// 桌面左侧的方形入口小窗：显示“化”字，点击打开主窗口，可拖动、可拉伸。
/// </summary>
public sealed class LauncherWindow : Window
{
    private readonly Border _root;
    private PixelPoint _pointerStartScreen;
    private PixelPoint _windowStart;
    private bool _dragging;
    private bool _dragStarted;
    private bool _ready;
    private bool _resizing;
    private PixelPoint _resizeStartScreen;
    private Size _resizeStartSize;

    public LauncherWindow()
    {
        Title = "化学方程式";
        SystemDecorations = SystemDecorations.None;
        CanResize = false;
        ShowInTaskbar = false;
        Topmost = true;
        WindowStartupLocation = WindowStartupLocation.Manual;
        Background = Brushes.Transparent;
        RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
        TransparencyLevelHint = [WindowTransparencyLevel.Transparent];
        MinWidth = 56;
        MinHeight = 56;
        Width = WindowManager.Config.Width;
        Height = WindowManager.Config.Height;

        var label = new TextBlock
        {
            Text = "化",
            FontSize = 72,
            FontWeight = FontWeight.Bold,
            Foreground = Brushes.White,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };

        var viewbox = new Viewbox
        {
            Child = label,
            Stretch = Stretch.Uniform,
            Margin = new Thickness(10)
        };

        _root = new Border
        {
            CornerRadius = new CornerRadius(14),
            Background = Palette.LauncherBackground,
            BorderBrush = Palette.AccentLight,
            BorderThickness = new Thickness(2),
            Child = viewbox,
            Cursor = new Cursor(StandardCursorType.Hand),
            BoxShadow = new BoxShadows(new BoxShadow
            {
                OffsetX = 0,
                OffsetY = 4,
                Blur = 16,
                Color = Color.FromArgb(90, 0, 0, 0)
            })
        };
        ToolTip.SetTip(_root, "点击打开化学方程式（拖动可移动，右下角可缩放）");

        var resize = new Border
        {
            Width = 16,
            Height = 16,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom,
            Cursor = new Cursor(StandardCursorType.BottomRightCorner),
            Background = new SolidColorBrush(Color.FromArgb(90, 255, 255, 255)),
            CornerRadius = new CornerRadius(3),
            Margin = new Thickness(0, 0, 3, 3),
            ZIndex = 10
        };
        ToolTip.SetTip(resize, "拖动右下角调整大小");
        resize.PointerPressed += OnResizePressed;
        resize.PointerMoved += OnResizeMoved;
        resize.PointerReleased += OnResizeReleased;

        _root.PointerPressed += OnRootPointerPressed;
        _root.PointerMoved += OnRootPointerMoved;
        _root.PointerReleased += OnRootPointerReleased;
        _root.DoubleTapped += (_, _) => WindowManager.ShowChemWindow();

        var contextMenu = new ContextMenu();
        var openItem = new MenuItem { Header = "打开化学方程式" };
        openItem.Click += (_, _) => WindowManager.ShowChemWindow();
        var hideItem = new MenuItem { Header = "隐藏小窗" };
        hideItem.Click += (_, _) => Close();
        contextMenu.Items.Add(openItem);
        contextMenu.Items.Add(hideItem);
        _root.ContextMenu = contextMenu;

        Content = new Grid
        {
            Children =
            {
                _root,
                resize
            }
        };

        Opened += OnOpened;
        PositionChanged += (_, _) => SaveBounds();
        Closed += (_, _) =>
        {
            SaveBounds();
            WindowManager.OnLauncherClosed(this);
        };
    }

    private void OnOpened(object? sender, EventArgs e)
    {
        WindowManager.Log($"OnOpened: position={Position} size={Width}x{Height}");
        // 平台窗口刚创建时系统还会做一次初始摆放，等它稳定下来再定位才不会被覆盖。
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            WindowManager.Log("timer tick");
            ApplyPosition();
        };
        timer.Start();
    }

    private void ApplyPosition()
    {
        var config = WindowManager.Config;
        var target = WindowManager.HasSavedPosition && config.X >= 0 && config.Y >= 0
            ? new PixelPoint((int)config.X, (int)config.Y)
            : WindowManager.DefaultLauncherPosition(this, Width, Height);

        ForcePosition(target);
        WindowManager.MarkPositionApplied();
        _ready = true;
        WindowManager.Log($"ApplyPosition: target={target} actual={Position} size={Width}x{Height}");
        SaveBounds();
    }

    private void ForcePosition(PixelPoint target)
    {
        var handle = TryGetPlatformHandle()?.Handle ?? IntPtr.Zero;
        if (handle != IntPtr.Zero)
        {
            NativeMethods.SetWindowPos(handle, IntPtr.Zero, target.X, target.Y, 0, 0,
                NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOZORDER | NativeMethods.SWP_NOACTIVATE);
        }

        Position = target;
    }

    private void OnRootPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (_resizing || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        _pointerStartScreen = this.PointToScreen(e.GetPosition(this));
        _windowStart = Position;
        _dragging = true;
        _dragStarted = false;
    }

    private void OnRootPointerMoved(object? sender, PointerEventArgs e)
    {
        if (!_dragging)
        {
            return;
        }

        var current = this.PointToScreen(e.GetPosition(this));
        var deltaX = current.X - _pointerStartScreen.X;
        var deltaY = current.Y - _pointerStartScreen.Y;
        if (!_dragStarted && Math.Abs(deltaX) < 4 && Math.Abs(deltaY) < 4)
        {
            return;
        }

        _dragStarted = true;
        Position = new PixelPoint(_windowStart.X + deltaX, _windowStart.Y + deltaY);
    }

    private void OnRootPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        var wasDragging = _dragStarted;
        _dragging = false;
        _dragStarted = false;

        if (!wasDragging && e.InitialPressMouseButton == MouseButton.Left)
        {
            WindowManager.ShowChemWindow();
        }
    }

    private void OnResizePressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        _resizing = true;
        _resizeStartScreen = this.PointToScreen(e.GetPosition(this));
        _resizeStartSize = new Size(Width, Height);
        e.Pointer.Capture(sender as IInputElement);
        e.Handled = true;
    }

    private void OnResizeMoved(object? sender, PointerEventArgs e)
    {
        if (!_resizing)
        {
            return;
        }

        var current = this.PointToScreen(e.GetPosition(this));
        var scale = RenderScaling <= 0 ? 1 : RenderScaling;
        Width = Math.Max(MinWidth, _resizeStartSize.Width + (current.X - _resizeStartScreen.X) / scale);
        Height = Math.Max(MinHeight, _resizeStartSize.Height + (current.Y - _resizeStartScreen.Y) / scale);
        e.Handled = true;
        SaveBounds();
    }

    private void OnResizeReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (!_resizing)
        {
            return;
        }

        _resizing = false;
        e.Pointer.Capture(null);
        e.Handled = true;
    }

    private void SaveBounds()
    {
        // 窗口显示时系统会先摆一个默认位置，那一次的变化不能写进配置。
        if (!_ready)
        {
            return;
        }

        if (double.IsNaN(Width) || Width <= 0)
        {
            return;
        }

        var config = WindowManager.Config;
        config.Width = Width;
        config.Height = Height;
        config.X = Position.X;
        config.Y = Position.Y;
        WindowManager.SaveConfig();
    }
}
