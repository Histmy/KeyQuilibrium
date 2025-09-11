using System.Diagnostics;
using System.Runtime.InteropServices;

namespace KeyQuilibrium.Recording.Hooks.Windows;

public class Hook : IHook
{
	private const int WmInput = 0x00FF;
	private const int WmDestroy = 0x0002;
	private const int RidInput = 0x10000003;
	private const int RimTypeKeyboard = 1;
	private const int RiKeyDown = 0b1;
	private const int RiKeyE0 = 0b10;
	private const int RiKeyE1 = 0b100;

	//private Dictionary<string, KeyListener> _whoAsked;
	private event KeyListener? KeyPressed;

	private readonly INativeMethods _nativeMethods;

	public Hook(INativeMethods nativeMethods)
	{
		_nativeMethods = nativeMethods;
		//_whoAsked = new Dictionary<string, KeyListener>();

		var messageThread = new Thread(RunMessageLoop)
		{
			IsBackground = false
		};
		messageThread.Start();
	}

	private void RunMessageLoop()
	{
		var wc = new NativeStructs.WndClass
		{
			lpfnWndProc = WndProcc,
			hInstance = Process.GetCurrentProcess().Handle,
			lpszClassName = "RawInputWndClass"
		};

		_nativeMethods.RegisterClass(wc);

		var hwnd = _nativeMethods.CreateWindowEx(
			0, wc.lpszClassName, "KeyQuilibrium Raw Input Hook Window",
			0, 0, 0, 0, 0,
			IntPtr.Zero, IntPtr.Zero, wc.hInstance, IntPtr.Zero);

		//_nativeMethods.ShowWindow(hwnd, 1);

		if (hwnd == IntPtr.Zero)
		{
			Console.WriteLine("Failed to create window");
			return;
		}

		NativeStructs.RawInputDevice[] rid =
		[
			new()
			{
				usUsagePage = 0x01,
				usUsage = 0x06, // Keyboard
				dwFlags = 0x00000100, // RIDEV_INPUTSINK
				hwndTarget = hwnd
			}
		];

		if (!_nativeMethods.RegisterRawInputDevices(rid, (uint)rid.Length,
			    (uint)Marshal.SizeOf<NativeStructs.RawInputDevice>()))
		{
			Console.WriteLine("Failed to register raw input devices");
			return;
		}

		Console.WriteLine("Listening for raw keyboard input...");

		while (_nativeMethods.GetMessage(out var msg, IntPtr.Zero, 0, 0))
		{
			_nativeMethods.TranslateMessage(in msg);
			_nativeMethods.DispatchMessage(in msg);
		}

		Console.WriteLine("Message loop exited.");
	}

	private void HandleKeyEvent(IntPtr lParam)
	{
		var headerSize = (uint)Marshal.SizeOf<NativeStructs.RawInputHeader>();
		uint dwSize = 0;

		// Get required size of the header
		_nativeMethods.GetRawInputData(lParam, RidInput, IntPtr.Zero, ref dwSize, headerSize);

		if (dwSize <= 0)
		{
			return;
		}

		var buffer = Marshal.AllocHGlobal((int)dwSize);
		try
		{
			// Load the data into buffer
			if (_nativeMethods.GetRawInputData(lParam, RidInput, buffer, ref dwSize, headerSize) != dwSize)
			{
				// If the return value isn't the same as size of the buffer, there was probably an error, we don't care
				// Maybe might be worth it catch it at some time in the future, but I don't care currently
				return;
			}

			var raw = Marshal.PtrToStructure<NativeStructs.RawInput>(buffer);

			// We only care about keyboard events
			if (raw.header.dwType != RimTypeKeyboard)
			{
				return;
			}

			var key = MakeKeyUnique(raw);
			if (key == null)
			{
				return;
			}

			Console.WriteLine($"output from keyboard: {raw.header.hDevice}");
			KeyPressed?.Invoke(new KeyState()
			{
				Code = key.Value,
				Down = (raw.keyboard.Flags & RiKeyDown) > 0
			});
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	private IntPtr WndProcc(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam)
	{
		switch (msg)
		{
			case WmInput:
				HandleKeyEvent(lParam);
				break;
			case WmDestroy:
				_nativeMethods.PostQuitMessage(0);
				break;
		}

		return _nativeMethods.DefWindowProc(hwnd, msg, wParam, lParam);
	}

	/// Unfortunately necessary method for distinguishing what the awful API is trying to tell us
	/// <returns>Unique key code or null if this event is only for legacy reasons and doesn't need to be recorded</returns>
	private static uint? MakeKeyUnique(NativeStructs.RawInput input)
	{
		var keyboard = input.keyboard;
		var e0Flag = (keyboard.Flags & RiKeyE0) > 0;

		if (keyboard is { MakeCode: 0x38, VKey: 0x11 })
		{
			// The right alt key acts as makecode 0x30 with VKey 0x11 (VK_CONTROL) followed by another makecode 0x30, but VKey 0x12 (VK_MENU).
			// We only want to transmit the key once, and we ignore this one, since on Windows 10 it also has the hDevice set to zero.
			Console.WriteLine($"Useless right alt detected: {keyboard.MakeCode:X2} {keyboard.VKey:X2} {keyboard.Flags:X2} {input.header.hDevice}");
			return null;
		}

		if (input.header.hDevice != IntPtr.Zero)
		{
			if (keyboard.MakeCode == 0x2A && e0Flag)
			{
				// This fake key is inserted (only on some keyboards) before the Printscreen key, or many other (e.g. delete, insert, home or arrows) keys that share the same make code.
				Console.WriteLine($"(hopefully) Fake shift detected: {keyboard.MakeCode:X2} {keyboard.VKey:X2} {keyboard.Flags:X2} {input.header.hDevice}");
				return null;
			}

			if (keyboard is { MakeCode: 0x45, VKey: 0xFF })
			{
				// Pause/Break key is a key sequence of left control with E1 flag, followed by NumLock with the regular flags, so branching based on the VKey is necessary.
				Console.WriteLine($"(hopefully) Fake control detected: {keyboard.MakeCode:X2} {keyboard.VKey:X2} {keyboard.Flags:X2} {input.header.hDevice}");
				return null;
			}

			// Many keys share make code, but can be distinguished by the E0 flag. (Mainly delete, insert, home etc.)
			var bottomBit = e0Flag ? 0b1u : 0u;
			// Some keys also need to be distinguished by the E1 flag.
			var anotherBit = (keyboard.Flags & RiKeyE1) > 0 ? 0b10u : 0u;
			return (uint)keyboard.MakeCode << 2 | anotherBit | bottomBit;
		}

		// For some stupid reason, media keys on USB keyboards are transmitted in a very different way.
		// As far as I can tell, this is due to the fact that keyboards behave as multiple HIDs in one, and the media keys are just emitted by the different device,
		// which for some reason has the handle and also the make code set to zero in this API.
		// Thanks for extra work, Microsoft.

		// The only thing we can distinguish here is the VKey. Thankfully, as Microsoft states in their documentation, their meaning should be standardized.

		var vKey = keyboard.VKey;
		var output = vKey | (uint.MaxValue ^ 0xFF); // VKey is one byte. We set the upper bits to 1 so it won't conflict with the other codes.

		// Media keys live in this range.
		if (vKey is < 0xA6 or > 0xB7)
		{
			// If we reach here, these still should be valid keys, but I would like to get notified about it.
			Console.WriteLine($"Unknown key from keyboard without handle: {keyboard.VKey:X2} {keyboard.Flags:X2}");
		}

		return output;
	}

	public void RegisterKeyListener(KeyListener keyListener)
	{
		KeyPressed += keyListener;
	}
}
