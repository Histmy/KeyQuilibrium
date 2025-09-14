namespace KeyQuilibrium.Recording.Hooks;

/// Tool for creating tables for translating hook specific codes to standardized KeyQuilibriumKey enum entries
public static class TranslationTableCreator
{
	private static bool _lastKeyPressed;
	private static uint _lastKeyCode;

	private static uint _escapeKeyCode;

	private static List<string> _instructions = [];
	private static HashSet<uint> _uniquenessCheck = [];
	private static HashSet<uint> _keysToIgnore = [];

	private static void WaitForKey()
	{
		while (true)
		{
			_lastKeyPressed = false;

			while (!_lastKeyPressed)
			{
				Thread.Sleep(10);
			}

			if (!_keysToIgnore.Contains(_lastKeyCode))
			{
				return;
			}
		}
	}

	private static void RegisterKey(KKs key)
	{
		Console.WriteLine($"You pressed key with code: {_lastKeyCode} for {key}");
		if (!_uniquenessCheck.Add(_lastKeyCode))
		{
			throw new InvalidDataException($"Key code {_lastKeyCode} is already used by another key. Fix the shitty hook and try again.");
		}

		_instructions.Add($$"""{ {{_lastKeyCode}}, KKs.{{key}} },""");
	}

	public static void Run(Hook hook)
	{
		_instructions = [];
		_uniquenessCheck = [];
		_keysToIgnore = [];

		hook.RegisterKeyListener(Listener);

		Console.WriteLine("Welcome to Translation Table Creator Tool for creating translation table!");
		Console.WriteLine("You will be asked to press every key that needs to have a mapping and in the end you will receive a Dictionary definition with the mappings you provided!");
		Console.WriteLine("If for some reason you don't want to provide a mapping for a key, just press the Escape key and it will be skipped.");
		Console.WriteLine("Are you ready? Let's start!");

		var keys = Enum.GetValues<KKs>().ToList();

		keys.Remove(KKs.Other);
		keys.Remove(KKs.Escape);

		Console.WriteLine("Before beginning, start by pressing the escape key.");

		WaitForKey();

		_escapeKeyCode = _lastKeyCode;
		RegisterKey(KKs.Escape);

		Console.WriteLine("Now, feel free to press any buttons you will need to press when creating the table that shouldn't be assigned to any KeyQuilibriumKey (eg. mouse buttons on Linux).");
		Console.WriteLine("When you want to proceed, press the escape key.");

		while (true)
		{
			WaitForKey();

			if (_lastKeyCode == _escapeKeyCode)
			{
				break;
			}

			_keysToIgnore.Add(_lastKeyCode);
		}

		Console.WriteLine("OK, let's get into recording the rest of the keys");

		foreach (var key in keys)
		{
			Console.WriteLine($"\nPlease, press the key for {key} (or Escape to skip)");

			WaitForKey();

			if (_lastKeyCode == _escapeKeyCode)
			{
				Console.WriteLine("Skipping this key.");
				_instructions.Add($$"""/*{ unentered, KKs.{{key}} },*/""");
				continue;
			}

			if (key is KKs.CapsLock or KKs.ScrollLock or KKs.NumLock)
			{
				Console.WriteLine("Please, press the key again, to put it back into the state how it was");

				WaitForKey();
			}

			RegisterKey(key);
		}

		Console.WriteLine("OK! Thanks for using Translation Table Creator!");
		Console.WriteLine("Here is your translation table:");

		Console.WriteLine("new Dictionary<uint, KKs> {");
		foreach (var instruction in _instructions)
		{
			Console.WriteLine(instruction);
		}

		Console.WriteLine("};");
	}

	private static void Listener(KeyState key)
	{
		if (!key.Down)
		{
			return;
		}

		//_lastKeyCode = key.Code; TODO: fix
		_lastKeyPressed = true;
	}
}
