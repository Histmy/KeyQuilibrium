using KeyQuilibrium.Recording.Hooks;
using Windows = KeyQuilibrium.Recording.Hooks.Windows;
using Linux = KeyQuilibrium.Recording.Hooks.Linux;

namespace KeyQuilibrium;

internal static class Program
{
	private static void Main()
	{
		Hook hook;

		if (OperatingSystem.IsLinux())
		{
			hook = new Linux.Hook();
		}
		else if (OperatingSystem.IsWindows())
		{
			hook = new Windows.Hook(new Windows.NativeMethods());
		}
		else
		{
			throw new NotSupportedException("Operating system not supported");
		}

		// Recording.Hooks.TranslationTableCreator.Run(hook);

		hook.RegisterKeyListener(k =>
		{
			var happened = k.Down ? "pressed" : "released";
			Console.WriteLine($"Key {happened}: " + k.Key);
		});
	}
}
