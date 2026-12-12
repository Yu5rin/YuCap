using System;
using System.Runtime.InteropServices;
using System.Text;

namespace YuCap;

/// <summary>
/// Lets a second launch hand its work to the instance already running instead
/// of failing. The capture device is exclusive, so only one instance can own
/// it — but the user who double-clicked the icon wants the window, not an
/// error box, and any switches they passed (`--fullscreen`, `--mode …`) should
/// still take effect.
///
/// The handoff uses WM_COPYDATA, which needs no shared file, pipe or port: the
/// command line is copied straight into the target process by the window
/// manager, and only a window that opts in ever sees it.
/// </summary>
internal static class SingleInstance
{
    /// <summary>Identifies our payload so no unrelated WM_COPYDATA is mistaken for it.</summary>
    public const int CopyDataId = 0x59754361;   // 'YuCa'

    public const int WmCopyData = 0x004A;

    /// <summary>Marks the main window so the second instance can find it.</summary>
    public static readonly string WindowMarker = "YuCap.MainWindow.6E1B4C" + AppPaths.InstanceSuffix;

    [StructLayout(LayoutKind.Sequential)]
    private struct CopyDataStruct
    {
        public IntPtr dwData;
        public int cbData;
        public IntPtr lpData;
    }

    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")] private static extern bool EnumWindows(EnumWindowsProc cb, IntPtr lParam);
    [DllImport("user32.dll")] private static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string? cls, string? title);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint msg, IntPtr wParam, ref CopyDataStruct lParam,
        uint flags, uint timeoutMs, out IntPtr result);
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool ChangeWindowMessageFilterEx(IntPtr hWnd, uint message, uint action, IntPtr changeFilterStruct);
    [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr hWnd, int cmd);
    [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr hWnd);
    [DllImport("user32.dll")] private static extern IntPtr GetPropW(IntPtr hWnd, string name);
    [DllImport("user32.dll")] private static extern bool SetPropW(IntPtr hWnd, string name, IntPtr value);
    [DllImport("user32.dll")] private static extern IntPtr RemovePropW(IntPtr hWnd, string name);

    private const int SwRestore = 9;
    private const uint SmtoAbortIfHung = 0x0002;
    private const uint MsgFltAllow = 1;

    /// <summary>Tag the window so <see cref="ActivateExisting"/> can find it, and let WM_COPYDATA from a lower-integrity
    /// process through: when this instance runs elevated (started "as administrator"), a normal second launch would
    /// otherwise have its message dropped by UIPI and the forwarded command line would be lost.</summary>
    public static void MarkWindow(IntPtr hWnd)
    {
        SetPropW(hWnd, WindowMarker, new IntPtr(1));
        try { ChangeWindowMessageFilterEx(hWnd, WmCopyData, MsgFltAllow, IntPtr.Zero); }
        catch (Exception ex) { Log.Info("single instance: could not allow WM_COPYDATA through UIPI - " + ex.Message); }
    }

    public static void UnmarkWindow(IntPtr hWnd) => RemovePropW(hWnd, WindowMarker);

    /// <summary>
    /// Find the running instance, restore and focus it, and forward the command
    /// line. Returns false if no marked window was found (it may be starting up
    /// or shutting down), in which case the caller should say so.
    /// </summary>
    public static bool ActivateExisting(string[] args)
    {
        IntPtr target = IntPtr.Zero;
        EnumWindows((h, _) =>
        {
            if (GetPropW(h, WindowMarker) == IntPtr.Zero) return true;
            target = h;
            return false;   // found it
        }, IntPtr.Zero);

        if (target == IntPtr.Zero) return false;

        if (IsIconic(target)) ShowWindow(target, SwRestore);
        SetForegroundWindow(target);

        // Nothing to forward for a plain launch.
        if (args.Length == 0) return true;

        string payload = string.Join('\n', args);
        IntPtr buffer = Marshal.StringToHGlobalUni(payload);
        try
        {
            var data = new CopyDataStruct
            {
                dwData = new IntPtr(CopyDataId),
                cbData = (payload.Length + 1) * 2,   // bytes, including the terminator
                lpData = buffer,
            };
            // A hung first instance must not hang the second one too: give up after 2 s.
            IntPtr sent = SendMessageTimeout(target, WmCopyData, IntPtr.Zero, ref data, SmtoAbortIfHung, 2000, out _);
            if (sent == IntPtr.Zero)
            {
                Log.Info("single instance: the running instance did not answer the forwarded command line (hung or busy)");
                return false;
            }
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
        return true;
    }

    /// <summary>Read a forwarded command line out of a WM_COPYDATA message.</summary>
    public static string[]? ReadForwardedArgs(IntPtr lParam)
    {
        try
        {
            var data = Marshal.PtrToStructure<CopyDataStruct>(lParam);
            if (data.dwData.ToInt64() != CopyDataId || data.lpData == IntPtr.Zero) return null;
            // Read exactly the copied block (cbData bytes), not up to a terminator the sender may have left out.
            if (data.cbData < 2 || data.cbData > 64 * 1024) return null;
            string s = Marshal.PtrToStringUni(data.lpData, data.cbData / 2);
            int end = s.IndexOf('\0');
            if (end >= 0) s = s.Substring(0, end);
            return s.Length == 0 ? null : s.Split('\n');
        }
        catch { return null; }
    }
}
