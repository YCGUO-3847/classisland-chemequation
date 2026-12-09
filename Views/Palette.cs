using Avalonia.Media;

namespace ChemEquation.Views;

/// <summary>
/// 界面配色（深色，与 ClassIsland 深色主题一致）。
/// </summary>
public static class Palette
{
    public static readonly IBrush Accent = new SolidColorBrush(Color.Parse("#9D82FF"));
    public static readonly IBrush AccentLight = new SolidColorBrush(Color.Parse("#C3B2FF"));
    public static readonly IBrush Danger = new SolidColorBrush(Color.Parse("#FF7A7A"));
    public static readonly IBrush Success = new SolidColorBrush(Color.Parse("#5BC97A"));
    public static readonly IBrush Text = new SolidColorBrush(Color.Parse("#EAEAF2"));
    public static readonly IBrush Subtle = new SolidColorBrush(Color.Parse("#9C9CB0"));
    public static readonly IBrush Surface = new SolidColorBrush(Color.Parse("#262631"));
    public static readonly IBrush SurfaceAlt = new SolidColorBrush(Color.Parse("#1C1C24"));
    public static readonly IBrush Line = new SolidColorBrush(Color.Parse("#3C3C4A"));
    public static readonly IBrush LauncherBackground = new SolidColorBrush(Color.Parse("#5B2BD9"));
}
