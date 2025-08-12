using Windows = KeyQuilibrium.Recording.Hooks.Windows;

namespace KeyQuilibrium;

internal static class Program
{
    private static void Main()
    {
        var hook = new Windows.Hook(new Windows.NativeMethods());
        //Windows.TranslationTableCreator.Run();

        hook.RegisterKeyListener(k =>
        {
            Console.WriteLine("Key released: " + k);

            Console.WriteLine($"According to the translator, this is {Windows.Translator.KeyCodeToKKs[k]}.");
        });
    }
}
