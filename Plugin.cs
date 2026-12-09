using Avalonia;
using Avalonia.Threading;
using ClassIsland.Core;
using ClassIsland.Core.Abstractions;
using ClassIsland.Core.Attributes;
using ClassIsland.Core.Extensions.Registry;
using ChemEquation.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ChemEquation;

/// <summary>
/// 化学方程式插件入口。
/// </summary>
[PluginEntrance]
public class Plugin : PluginBase
{
    public override void Initialize(HostBuilderContext context, IServiceCollection services)
    {
        WindowManager.Initialize(PluginConfigFolder);
        services.AddComponent<ChemComponent>();
        HookLifecycle();
    }

    private static void HookLifecycle()
    {
        // 插件初始化发生在应用启动完成之前，此时订阅 AppStarted 即可。
        if (Application.Current is AppBase app)
        {
            app.AppStarted += OnAppStarted;
            app.AppStopping += OnAppStopping;
            return;
        }

        // 少数情况下初始化时应用对象还没就绪，退到 UI 线程再试一次。
        Dispatcher.UIThread.Post(() =>
        {
            if (Application.Current is not AppBase lateApp)
            {
                return;
            }

            lateApp.AppStarted += OnAppStarted;
            lateApp.AppStopping += OnAppStopping;
            WindowManager.ShowLauncher();
        }, DispatcherPriority.Background);
    }

    private static void OnAppStarted(object? sender, EventArgs e)
    {
        Dispatcher.UIThread.Post(WindowManager.ShowLauncher, DispatcherPriority.Background);
    }

    private static void OnAppStopping(object? sender, EventArgs e)
    {
        WindowManager.Shutdown();
    }
}
