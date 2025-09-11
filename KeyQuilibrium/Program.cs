using KeyQuilibrium.Recording;
using KeyQuilibrium.Recording.Hooks;
using Windows = KeyQuilibrium.Recording.Hooks.Windows;
using Linux = KeyQuilibrium.Recording.Hooks.Linux;

namespace KeyQuilibrium;

internal static class Program
{
	private static void Main()
	{
		IHook hook;
		Dictionary<uint, KKs> table;

		if (OperatingSystem.IsLinux())
		{
			hook = new Linux.Hook();
			table = Linux.Translator.KeyCodesToKKs;
		}
		else if (OperatingSystem.IsWindows())
		{
			hook = new Windows.Hook(new Windows.NativeMethods());
			table = Windows.Translator.KeyCodeToKKs;
		}
		else
		{
			throw new NotSupportedException("Operating system not supported");
		}

		// Recording.Hooks.TranslationTableCreator.Run(hook);

		hook.RegisterKeyListener(k =>
		{
			var happened = k.Down ? "pressed" : "released";
			Console.WriteLine($"Key {happened}: " + k.Code);

			if (table.TryGetValue(k.Code, out var value))
			{
				Console.WriteLine($"According to the translator, this is {value}.");
			}
		});
	}
}
