using System;
using System.Runtime.InteropServices;
using Raylib_cs;

namespace Compass.Windows;

// Supposed to make the window behave properly on Windows, instead of animating instantly
internal static class WindowBehaviour
{
    private const int WindowStyleIndex = -16;
    private const int WindowProcedureIndex = -4;
    private const nint AnimatedFrameStyles = 0x00C00000 | 0x00040000 | 0x00020000 | 0x00010000;
    private const uint CalculateFrameSizeMessage = 0x0083;
    private const uint FrameChangedFlags = 0x0001 | 0x0002 | 0x0004 | 0x0020;
    private const uint NearestMonitor = 2;

    private static readonly WindowProcedure FrameProcedure = HandleMessage;
    private static nint OriginalProcedure;

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    private static extern nint GetWindowLongPtr(nint windowHandle, int index);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    private static extern nint SetWindowLongPtr(nint windowHandle, int index, nint value);

    [DllImport("user32.dll", EntryPoint = "CallWindowProcW")]
    private static extern nint CallWindowProc(nint procedure, nint windowHandle, uint message, nint wParam, nint lParam);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(nint windowHandle, nint insertAfter, int x, int y, int width, int height, uint flags);

    [DllImport("user32.dll")]
    private static extern bool IsZoomed(nint windowHandle);

    [DllImport("user32.dll")]
    private static extern nint MonitorFromWindow(nint windowHandle, uint flags);

    [DllImport("user32.dll", EntryPoint = "GetMonitorInfoW")]
    private static extern bool GetMonitorInfo(nint monitorHandle, ref MonitorInfo monitorInfo);

    public static void Install(nint windowHandle)
    {
        if (!OperatingSystem.IsWindows())
            return;

        nint procedurePointer = Marshal.GetFunctionPointerForDelegate(FrameProcedure);
        OriginalProcedure = SetWindowLongPtr(windowHandle, WindowProcedureIndex, procedurePointer);

        nint currentStyle = GetWindowLongPtr(windowHandle, WindowStyleIndex);
        SetWindowLongPtr(windowHandle, WindowStyleIndex, currentStyle | AnimatedFrameStyles);
        SetWindowPos(windowHandle, 0, 0, 0, 0, 0, FrameChangedFlags);
    }

    private static nint HandleMessage(nint windowHandle, uint message, nint wParam, nint lParam)
    {
        if (message != CalculateFrameSizeMessage)
            return CallWindowProc(OriginalProcedure, windowHandle, message, wParam, lParam);

        if (!IsZoomed(windowHandle))
            return 0;

        MonitorInfo monitorInfo = new() { Size = Marshal.SizeOf<MonitorInfo>() };
        GetMonitorInfo(MonitorFromWindow(windowHandle, NearestMonitor), ref monitorInfo);
        Marshal.StructureToPtr(monitorInfo.WorkArea, lParam, false);
        return 0;
    }

    private delegate nint WindowProcedure(nint windowHandle, uint message, nint wParam, nint lParam);

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MonitorInfo
    {
        public int Size;
        public NativeRect MonitorArea;
        public NativeRect WorkArea;
        public uint Flags;
    }

    private const int DwmWindowCornerPreferenceAttribute = 33;
    private const int DwmRoundCornerPreference = 2;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(nint windowHandle, int attribute, ref int attributeValue, int attributeSize);

    public static unsafe void EnableRoundedCorners()
    {
        // Older Windows versions do not support it
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000))
        {
            return;
        }

        nint windowHandle = (nint)Raylib.GetWindowHandle();
        int cornerPreference = DwmRoundCornerPreference;

        _ = DwmSetWindowAttribute(windowHandle, DwmWindowCornerPreferenceAttribute, ref cornerPreference, sizeof(int));
    }
}
