namespace Uncapped.Signals;

public struct ShowAbilityTooltipSignal
{
	[CompilerGenerated]
	private readonly AbilityGroup <AbilityGroup>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <HotKeyName>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly uint <ArmyId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly uint <EntityId>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly IntKey<UnitType> <UnitType>k__BackingField; //Field offset: 0x18

	public AbilityGroup AbilityGroup
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
	}

	public uint ArmyId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 112
	}

	public uint EntityId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
	}

	public string HotKeyName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
	}

	public IntKey<UnitType> UnitType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
	}

	public ShowAbilityTooltipSignal(AbilityGroup abilityGroup, string hotKeyName, uint armyId, uint entityId, IntKey<UnitType> unitType) { }

	[CompilerGenerated]
	[IsReadOnly]
	public AbilityGroup get_AbilityGroup() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_ArmyId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_EntityId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_HotKeyName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntKey<UnitType> get_UnitType() { }

}

