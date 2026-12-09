using System.Runtime.InteropServices;

namespace ChemEquation.Views;

/// <summary>
/// 直接调用 Win32 定位窗口，避免依赖 Avalonia 的窗口定位时序。
/// </summary>
internal static class NativeMethods
{
    public const uint SWP_NOSIZE = 0x0001;
    public const uint SWP_NOZORDER = 0x0004;
    public const uint SWP_NOACTIVATE = 0x0010;

    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint flags);
}
