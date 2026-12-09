using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using ClassIsland.Core.Abstractions.Controls;
using ClassIsland.Core.Attributes;

namespace ChemEquation.Views;

/// <summary>
/// 主界面上的“化”字组件，点一下打开方程式主窗口。
/// </summary>
[ComponentInfo(
    "3F2A9C41-8B7E-4D6A-9E15-2C8D7A5B1E90",
    "化学方程式",
    "\uE9B0",
    "点一下打开化学方程式主窗口")]
public class ChemComponent : ComponentBase
{
    public ChemComponent()
    {
        var button = new Button
        {
            Content = new TextBlock
            {
                Text = "化",
                FontSize = 26,
                FontWeight = FontWeight.Bold,
                Foreground = Brushes.White
            },
            Width = 52,
            Height = 52,
            Padding = new Thickness(0),
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            Background = Palette.LauncherBackground,
            BorderThickness = new Thickness(0),
            CornerRadius = new CornerRadius(10)
        };

        ToolTip.SetTip(button, "打开化学方程式");
        button.Click += (_, _) => WindowManager.ShowChemWindow();

        Content = button;
    }
}
