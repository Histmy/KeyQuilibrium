namespace KeyQuilibrium.Recording.Hooks;

public record KeyState
{
	public required KKs Key { get; init; }
	public required bool Down { get; init; }
};
