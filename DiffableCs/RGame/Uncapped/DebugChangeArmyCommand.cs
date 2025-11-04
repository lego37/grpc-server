namespace Uncapped;

public class DebugChangeArmyCommand : ICommand
{
	private uint _armyId; //Field offset: 0x10
	private Deck _deck; //Field offset: 0x18
	private StaticGameData _staticGameData; //Field offset: 0x20
	private AccountService _accountService; //Field offset: 0x28
	private Cosmetics _cosmetics; //Field offset: 0x30
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x38

	public DebugChangeArmyCommand(uint armyId, Deck deck, StaticGameData staticGameData, AccountService accountService, Cosmetics cosmetics, ClientGlobalConfigDefinition clientGlobalConfig) { }

	public override InputAction ToProto() { }

}

