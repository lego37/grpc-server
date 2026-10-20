namespace Uncapped;

public struct SelectionChangedArgs
{
	[CompilerGenerated]
	private readonly HashSet<UInt32> <SelectionSetBefore>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IReadOnlyUnitSelectionSet <SelectionSetAfter>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly Unit <ConfirmingUnit>k__BackingField; //Field offset: 0x10

	public Unit ConfirmingUnit
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
	}

	public IReadOnlyUnitSelectionSet SelectionSetAfter
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
	}

	public HashSet<UInt32> SelectionSetBefore
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
	}

	public SelectionChangedArgs(HashSet<UInt32> before, IReadOnlyUnitSelectionSet after, Unit confirmingUnit) { }

	public bool DidSelectionActuallyChange() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Unit get_ConfirmingUnit() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IReadOnlyUnitSelectionSet get_SelectionSetAfter() { }

	[CompilerGenerated]
	[IsReadOnly]
	public HashSet<UInt32> get_SelectionSetBefore() { }

}

