using System.Text.Json;
using Avalonia;
using Avalonia.Controls;

namespace ChemEquation.Views;

/// <summary>
/// 小方框的位置与大小，持久化到插件配置目录。
/// </summary>
public sealed class LauncherConfig
{
    public double X { get; set; } = -1;
    public double Y { get; set; } = -1;
    public double Width { get; set; } = 96;
    public double Height { get; set; } = 96;
    public bool ShowLauncher { get; set; } = true;
}

/// <summary>
/// 窗口与配置文件的管理者（单例集合）。
/// </summary>
public static class WindowManager
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private static string _configDirectory = "";
    private static string _configPath = "";

    private static LauncherWindow? _launcher;
    private static ChemWindow? _chem;
    private static PeriodicTableWindow? _periodic;

    public static LauncherConfig Config { get; private set; } = new();

    /// <summary>
    /// 是否已经有用户保存过的小窗位置。首次启动时要摆到默认位置。
    /// </summary>
    public static bool HasSavedPosition { get; private set; }

    public static void MarkPositionApplied() => HasSavedPosition = true;

    public static void Initialize(string pluginConfigFolder)
    {
        _configDirectory = pluginConfigFolder;
        Directory.CreateDirectory(_configDirectory);
        _configPath = Path.Combine(_configDirectory, "launcher.json");

        if (File.Exists(_configPath))
        {
            HasSavedPosition = true;
            try
            {
                Config = JsonSerializer.Deserialize<LauncherConfig>(File.ReadAllText(_configPath)) ?? new LauncherConfig();
            }
            catch
            {
                Config = new LauncherConfig();
                HasSavedPosition = false;
            }
        }

        Config.Width = Math.Max(56, Config.Width);
        Config.Height = Math.Max(56, Config.Height);
        Log($"Initialize: dir={_configDirectory} configFile={File.Exists(_configPath)}");
    }

    public static void SaveConfig()
    {
        if (string.IsNullOrEmpty(_configPath))
        {
            return;
        }

        try
        {
            File.WriteAllText(_configPath, JsonSerializer.Serialize(Config, JsonOptions));
        }
        catch
        {
            // 配置写不进去不应该影响主流程。
        }
    }

    /// <summary>
    /// 显示桌面左侧的“化”字入口小窗。
    /// </summary>
    public static void ShowLauncher()
    {
        if (!Config.ShowLauncher)
        {
            return;
        }

        if (_launcher is { IsVisible: true })
        {
            _launcher.Activate();
            return;
        }

        _launcher = new LauncherWindow();
        _launcher.Show();
    }

    public static void ToggleLauncher()
    {
        if (_launcher is { IsVisible: true })
        {
            _launcher.Close();
            _launcher = null;
        }
        else
        {
            ShowLauncher();
        }
    }

    /// <summary>
    /// 打开（或激活）方程式主窗口。
    /// </summary>
    public static void ShowChemWindow()
    {
        if (_chem is not null && _chem.IsVisible)
        {
            _chem.Activate();
            return;
        }

        _chem = new ChemWindow();
        _chem.Show();
    }

    public static void ShowPeriodicTable()
    {
        if (_periodic is not null && _periodic.IsVisible)
        {
            _periodic.Activate();
            return;
        }

        _periodic = new PeriodicTableWindow();
        _periodic.Show();
    }

    /// <summary>
    /// 写一行诊断日志到插件配置目录（仅用于排查定位问题）。
    /// </summary>
    public static void Log(string message)
    {
        try
        {
            if (string.IsNullOrEmpty(_configDirectory))
            {
                return;
            }

            File.AppendAllText(Path.Combine(_configDirectory, "diagnostics.log"),
                $"{DateTime.Now:HH:mm:ss.fff} {message}{Environment.NewLine}");
        }
        catch
        {
            // 忽略。
        }
    }

    /// <summary>
    /// 计算小窗第一次出现时的默认位置：屏幕左侧居中。
    /// </summary>
    public static PixelPoint DefaultLauncherPosition(Window window, double width, double height)
    {
        var screen = window.Screens.Primary ?? window.Screens.All.FirstOrDefault();
        if (screen is null)
        {
            Log("DefaultLauncherPosition: no screen, fallback 40,200");
            return new PixelPoint(40, 200);
        }

        var area = screen.WorkingArea;
        var scaling = screen.Scaling <= 0 ? 1 : screen.Scaling;
        var x = area.X + (int)(24 * scaling);
        var y = area.Y + (int)Math.Max(0, (area.Height - height * scaling) / 2);
        Log($"DefaultLauncherPosition: workingArea={area} scaling={scaling} size={width}x{height} -> {x},{y}");
        return new PixelPoint(x, y);
    }

    public static void Shutdown()
    {
        SaveConfig();
        _chem?.Close();
        _periodic?.Close();
        _launcher?.Close();
        _chem = null;
        _periodic = null;
        _launcher = null;
    }

    internal static void OnLauncherClosed(LauncherWindow window)
    {
        if (ReferenceEquals(_launcher, window))
        {
            _launcher = null;
        }
    }
}
