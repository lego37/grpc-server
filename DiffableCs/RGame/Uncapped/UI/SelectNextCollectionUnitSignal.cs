namespace Uncapped.UI;

[IsReadOnly]
public struct SelectNextCollectionUnitSignal
{
	[CompilerGenerated]
	private readonly IntKey<UnitType> <CurrentUnit>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly bool <IsPrevious>k__BackingField; //Field offset: 0x4

	public IntKey<UnitType> CurrentUnit
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	public bool IsPrevious
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SelectNextCollectionUnitSignal(IntKey<UnitType> currentUnit, bool isPrevious) { }

	[CompilerGenerated]
	public IntKey<UnitType> get_CurrentUnit() { }

	[CompilerGenerated]
	public bool get_IsPrevious() { }

}

