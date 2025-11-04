namespace Uncapped.Signals;

public struct CosmeticArmyColorsLoadedSignal
{
	[CompilerGenerated]
	private readonly uint <ArmyId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly CosmeticArmyColors <ArmyColors>k__BackingField; //Field offset: 0x8

	public CosmeticArmyColors ArmyColors
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
	}

	public uint ArmyId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
	}

	public CosmeticArmyColorsLoadedSignal(uint armyId, CosmeticArmyColors armyColors) { }

	[CompilerGenerated]
	[IsReadOnly]
	public CosmeticArmyColors get_ArmyColors() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_ArmyId() { }

}

