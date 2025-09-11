namespace KeyQuilibrium.Recording.Hooks;

public delegate void KeyListener(KeyState key); // TODO: Change to a more specific type and put it in a separate file

public interface IHook
{
	void RegisterKeyListener(KeyListener keyListener);
}
