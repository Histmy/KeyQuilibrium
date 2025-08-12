namespace KeyQuilibrium.Recording.Hooks.Windows;

public static class TranslationTableCreator
{
    private static bool _lastKeyPressed;
    private static uint _lastKeyCode;

    private static uint _escapeKeyCode;


    public static void Run()
    {
        var hook = new Hook(new NativeMethods());

        hook.RegisterKeyListener(Listener);

        var instructions = new List<string>();

        var uniquesnessCheck = new HashSet<uint>();

        Console.WriteLine("Welcome to Translation Table Creator Tool for creating translation table for the Windows Hook!");
        Console.WriteLine(
            "You will be asked to press every key that needs to have a mapping and in the end you will recieve a Dictionary definition with the mappings you provided!");
        Console.WriteLine("If for some reason you don't want to provide a mapping for a key, just press the Escape key and it will be skipped.");
        Console.WriteLine("Are you ready? Let's start!");

        var keys = Enum.GetValues<KKs>().ToList();

        keys.Remove(KKs.Other);
        keys.Remove(KKs.Escape); // Remove Escape key from the list of keys to be pressed
        keys.Insert(0, KKs.Escape); // Add Escape key at the beginning

        foreach (var key in keys)
        {
            Console.WriteLine($"\nPlease, press the key for {key} (or Escape to skip)");

            while (!_lastKeyPressed)
            {
                Thread.Sleep(10);
            }

            _lastKeyPressed = false;

            if (key == KKs.Escape)
            {
                _escapeKeyCode = _lastKeyCode;
            }

            if (_lastKeyCode == _escapeKeyCode && key != KKs.Escape)
            {
                Console.WriteLine("Skipping this key.");
                instructions.Add($$"""/*{ unentered, KKs.{{key}} }*/,""");
                continue;
            }

            if (key is KKs.CapsLock or KKs.ScrollLock or KKs.NumLock)
            {
                Console.WriteLine("Please, press the key again, to put it back into the state how it was");

                while (!_lastKeyPressed)
                {
                    Thread.Sleep(10);
                }

                _lastKeyPressed = false;
            }

            Console.WriteLine($"You pressed key with code: {_lastKeyCode} for {key}");
            if (!uniquesnessCheck.Add(_lastKeyCode))
            {
                throw new InvalidDataException($"Key code {_lastKeyCode} for {key} is already used by another key. Fix the shitty hook and try again.");
            }

            instructions.Add($$"""{ {{_lastKeyCode}}, KKs.{{key}} },""");
        }

        Console.WriteLine("OK! Thanks for using Translation Table Creator!");
        Console.WriteLine("Here is your translation table:");

        Console.WriteLine("new Dictionary<uint, KKs> {");
        foreach (var instruction in instructions)
        {
            Console.WriteLine(instruction);
        }

        Console.WriteLine("};");
    }

    private static void Listener(uint keyCode)
    {
        _lastKeyCode = keyCode;
        _lastKeyPressed = true;
    }
}
