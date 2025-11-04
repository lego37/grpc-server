namespace Uncapped;

public class DebugUpdateGameConfigCommand : ICommand
{
	private GameConfig _gameConfig; //Field offset: 0x10

	public DebugUpdateGameConfigCommand(GameConfig gameConfig) { }

	public override InputAction ToProto() { }

}

