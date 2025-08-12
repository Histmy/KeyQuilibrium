using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace KeyQuilibrium.Recording.Hooks.Windows;

public partial class NativeMethods : INativeMethods
{
    private const string DllName = "user32.dll";

    // If anybody finds a way to make this work with LibraryImport, feel free to do it.
    [SuppressMessage("Interoperability", "SYSLIB1054")]
    [DllImport(DllName, EntryPoint = "RegisterClassW", SetLastError = true)]
    private static extern ushort _RegisterClass(NativeStructs.WndClass lpWndClass);

    public ushort RegisterClass(in NativeStructs.WndClass lpWndClass) =>
        _RegisterClass(lpWndClass);

    [LibraryImport(DllName, EntryPoint = "CreateWindowExW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    private static partial IntPtr _CreateWindowEx(
        uint dwExStyle, string lpClassName, string lpWindowName,
        uint dwStyle, int x, int y, int nWidth, int nHeight,
        IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam);

    public IntPtr CreateWindowEx(
        uint dwExStyle, string lpClassName, string lpWindowName,
        uint dwStyle, int x, int y, int nWidth, int nHeight,
        IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam) =>
        _CreateWindowEx(dwExStyle, lpClassName, lpWindowName,
            dwStyle, x, y, nWidth, nHeight,
            hWndParent, hMenu, hInstance, lpParam);

    [LibraryImport(DllName, EntryPoint = "RegisterRawInputDevices", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool _RegisterRawInputDevices(
        [In] NativeStructs.RawInputDevice[] pRawInputDevices,
        uint uiNumDevices,
        uint cbSize);

    public bool RegisterRawInputDevices(
        in NativeStructs.RawInputDevice[] pRawInputDevices,
        uint uiNumDevices,
        uint cbSize) =>
        _RegisterRawInputDevices(pRawInputDevices, uiNumDevices, cbSize);

    [LibraryImport(DllName, EntryPoint = "GetRawInputData", SetLastError = true)]
    private static partial uint _GetRawInputData(
        IntPtr hRawInput,
        uint uiCommand,
        IntPtr pData,
        ref uint pcbSize,
        uint cbSizeHeader);

    public uint GetRawInputData(
        IntPtr hRawInput,
        uint uiCommand,
        IntPtr pData,
        ref uint pcbSize,
        uint cbSizeHeader) =>
        _GetRawInputData(hRawInput, uiCommand, pData, ref pcbSize, cbSizeHeader);

    [LibraryImport(DllName, EntryPoint = "GetMessageW", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool _GetMessage(out NativeStructs.Msg lpMsg, IntPtr hWnd, uint wMsgFilterMin,
        uint wMsgFilterMax);

    public bool GetMessage(out NativeStructs.Msg lpMsg, IntPtr hWnd, uint wMsgFilterMin, uint wMsgFilterMax) =>
        _GetMessage(out lpMsg, hWnd, wMsgFilterMin, wMsgFilterMax);

    [LibraryImport(DllName, EntryPoint = "TranslateMessage", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool _TranslateMessage(in NativeStructs.Msg lpMsg);

    public bool TranslateMessage(in NativeStructs.Msg lpMsg) =>
        _TranslateMessage(lpMsg);

    [LibraryImport(DllName, EntryPoint = "DispatchMessageW", SetLastError = true)]
    private static partial IntPtr _DispatchMessage(in NativeStructs.Msg lpmsg);

    public IntPtr DispatchMessage(in NativeStructs.Msg lpmsg) =>
        _DispatchMessage(lpmsg);

    [LibraryImport(DllName, EntryPoint = "PostQuitMessage", SetLastError = true)]
    private static partial void _PostQuitMessage(int nExitCode);

    public void PostQuitMessage(int nExitCode) =>
        _PostQuitMessage(nExitCode);

    [LibraryImport(DllName, EntryPoint = "DefWindowProcW", SetLastError = true)]
    private static partial IntPtr _DefWindowProc(IntPtr hWnd, uint uMsg, IntPtr wParam, IntPtr lParam);

    public IntPtr DefWindowProc(IntPtr hWnd, uint uMsg, IntPtr wParam, IntPtr lParam) =>
        _DefWindowProc(hWnd, uMsg, wParam, lParam);

    [LibraryImport(DllName, EntryPoint = "ShowWindow", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool _ShowWindow(IntPtr hWnd, int nCmdShow);

    public bool ShowWindow(IntPtr hWnd, int nCmdShow) =>
        _ShowWindow(hWnd, nCmdShow);
}
