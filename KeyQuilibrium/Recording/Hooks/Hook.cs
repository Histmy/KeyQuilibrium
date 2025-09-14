namespace KeyQuilibrium.Recording.Hooks;

public delegate void KeyListener(KeyState key); // TODO: Change to a more specific type and put it in a separate file

public abstract class Hook(Dictionary<uint, KKs> table)
{
	private event KeyListener? KeyPressed;

	public void RegisterKeyListener(KeyListener keyListener)
	{
		KeyPressed += keyListener;
	}

	protected void TransmitKey(uint code, bool down)
	{
		if (!table.TryGetValue(code, out var key))
		{
			// Currently only transmits KKs, will change in future
			return;
		}

		var state = new KeyState
		{
			Key = key,
			Down = down
		};

		KeyPressed?.Invoke(state);
	}
}
