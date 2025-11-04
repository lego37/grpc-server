namespace Uncapped.UI;

[IsReadOnly]
public struct DeckChangedEvent
{
	[CompilerGenerated]
	private readonly BIClientDeckModifiedActionType <Action>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IntKey<UnitType> <PreviousUnit>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private readonly IntKey<UnitType> <NewUnit>k__BackingField; //Field offset: 0x8

	public BIClientDeckModifiedActionType Action
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	public IntKey<UnitType> NewUnit
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public IntKey<UnitType> PreviousUnit
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public DeckChangedEvent(BIClientDeckModifiedActionType action, IntKey<UnitType> previousUnit, IntKey<UnitType> newUnit) { }

	[CompilerGenerated]
	public BIClientDeckModifiedActionType get_Action() { }

	[CompilerGenerated]
	public IntKey<UnitType> get_NewUnit() { }

	[CompilerGenerated]
	public IntKey<UnitType> get_PreviousUnit() { }

}

