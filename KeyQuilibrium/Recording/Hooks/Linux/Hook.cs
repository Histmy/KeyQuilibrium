using System.Runtime.InteropServices;

namespace KeyQuilibrium.Recording.Hooks.Linux;

public class Hook : IHook
{
	private event KeyListener? KeyPressed;

	[StructLayout(LayoutKind.Sequential)]
	private struct TimeVal
	{
		public long Seconds;
		public long Microseconds;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct InputEvent
	{
		public TimeVal Time;

		// The type of event (key press, mouse movement, etc.)
		public ushort Type;

		// The key itself
		public ushort Code;

		// 0 = up, 1 = down, 2 = autorepeat
		public int Value;
	}

	private const int EvKey = 0x01;

	private void ReadDevice(string path)
	{
		using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		using var reader = new BinaryReader(stream);

		var size = Marshal.SizeOf<InputEvent>();
		var buffer = new byte[size];

		Console.WriteLine($"[+] Opened {path}");

		while (true)
		{
			var read = reader.Read(buffer, 0, size);
			if (read < size)
			{
				break;
			}

			var ev = MemoryMarshal.Cast<byte, InputEvent>(buffer)[0];

			//Console.WriteLine($"RAW {ev.Type} {ev.Code} {ev.Value} {path}");

			if (ev.Type != EvKey || ev.Value == 2)
			{
				continue;
			}

			// Awesome thing about this Linux API compared to the Windows one is that there is no need to make the key codes unique, since they already are.
			// Thanks, Linus, or whoever is responsible for this phenomenal decision.

			KeyPressed?.Invoke(new KeyState
			{
				Code = ev.Code,
				Down = ev.Value == 1
			});
		}
	}

	private static string[] EnumerateDevices()
	{
		//var devices = Directory.GetFiles("/dev/input/by-id", "*");
		var devices = Directory.GetFiles("/dev/input/", "event*");

		if (devices.Length == 0)
		{
			//Console.WriteLine("No input devices found under /dev/input/");
			throw new ApplicationException("No devices found");
		}

		return devices;
	}

	private void StartListening(string device)
	{
		var thread = new Thread(() => ReadDevice(device))
		{
			IsBackground = false
		};

		thread.Start();
	}

	// Listen for everything
	public Hook()
	{
		var devices = EnumerateDevices();

		// Start a thread for each device
		foreach (var dev in devices)
		{
			StartListening(dev);
		}
	}

	// Listen only for a specific device
	public Hook(string device)
	{
		StartListening(device);
	}

	public void RegisterKeyListener(KeyListener keyListener)
	{
		KeyPressed += keyListener;
	}
}
