using KeyQuilibrium.Recording.Hooks;

namespace KeyQuilibrium.Recording;

/// Converts simple and complex KeyQuilibrium key events from a hook to concrete keys on a layout
public class Convertor
{
	private readonly Dictionary<KKs, List<Key>> _mapping;

	private event Action<List<Key>>? KeysPressed;

	public Convertor(Hook hook, Dictionary<KKs, List<Key>> mapping)
	{
		hook.RegisterKeyListener(HandleKey);
		_mapping = mapping;
	}

	public void AddHandler(Action<List<Key>> handler)
	{
		KeysPressed += handler;
	}

	private void HandleKey(KeyState state)
	{
		if (state.Down)
		{
			return;
		}

		if (_mapping.TryGetValue(state.Key, out var key))
		{
			KeysPressed?.Invoke(key);
		}
	}
}
