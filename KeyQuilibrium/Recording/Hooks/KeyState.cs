namespace KeyQuilibrium.Recording.Hooks;

public record KeyState
{
	public required uint Code { get; init; }
	public required bool Down { get; init; }
};
