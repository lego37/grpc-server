namespace Uncapped;

public class TargetUnitAbilityCaster : TargetAbilityCaster
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public IReadOnlySimFrameComponentBuffers frameBuffers; //Field offset: 0x10
		public uint abilityId; //Field offset: 0x18
		public bool excludeSelf; //Field offset: 0x1C
		public TargetUnitAbilityCaster <>4__this; //Field offset: 0x20

		public <>c__DisplayClass8_0() { }

		internal bool <GetCasters>b__0(uint entityId) { }

	}

	protected uint _targetEntity; //Field offset: 0x50
	protected Simulation _simulation; //Field offset: 0x58
	protected SignalRouter _signalRouter; //Field offset: 0x60

	public virtual bool CanTargetUnits
	{
		 get { } //Length: 3
	}

	public TargetUnitAbilityCaster(AbilityGroup abilityGroup, CursorManager cursorProvider, Simulation sim, UnitManager unitManager, SignalRouter signalRouter) { }

	[CompilerGenerated]
	private bool <ProcessPointerInput>g__PassesRuntimeConstraint|7_0(ValueTuple<IntKey`1<UnitType>, UInt32> tuple) { }

	public virtual bool get_CanTargetUnits() { }

	protected IEnumerable<UInt32> GetCasters(IEnumerable<UInt32> units, uint abilityId, bool excludeSelf) { }

	public virtual CasterInputResult ProcessMapInput(UnitSelectionSet selectionSet, Vector3 mapPosition, bool previewOnly) { }

	public virtual CasterInputResult ProcessPointerInput(UnitSelectionSet selectionSet, Vector2 position, bool previewOnly) { }

	private bool TargetPassesRuntimeConstraint(TargetAbilityConstraintConfig targetConstraint) { }

}

