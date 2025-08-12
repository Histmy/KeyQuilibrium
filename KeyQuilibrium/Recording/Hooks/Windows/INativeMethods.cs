using System.Runtime.InteropServices;

namespace KeyQuilibrium.Recording.Hooks.Windows;

public interface INativeMethods
{
    ushort RegisterClass(in NativeStructs.WndClass lpWndClass);

    IntPtr CreateWindowEx(
        uint dwExStyle, string lpClassName, string lpWindowName,
        uint dwStyle, int x, int y, int nWidth, int nHeight,
        IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam);

    bool RegisterRawInputDevices(
        in NativeStructs.RawInputDevice[] pRawInputDevices,
        uint uiNumDevices,
        uint cbSize);

    uint GetRawInputData(
        IntPtr hRawInput,
        uint uiCommand,
        IntPtr pData,
        ref uint pcbSize,
        uint cbSizeHeader);

    bool GetMessage(out NativeStructs.Msg lpMsg, IntPtr hWnd, uint wMsgFilterMin, uint wMsgFilterMax);
    bool TranslateMessage(in NativeStructs.Msg lpMsg);
    IntPtr DispatchMessage(in NativeStructs.Msg lpmsg);
    void PostQuitMessage(int nExitCode);
    IntPtr DefWindowProc(IntPtr hWnd, uint uMsg, IntPtr wParam, IntPtr lParam);
    bool ShowWindow(IntPtr hWnd, int nCmdShow);
}
