namespace Uncapped;

public class TargetGroundAbilityCaster : TargetAbilityCaster
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public uint abilityId; //Field offset: 0x10
		public IReadOnlySimFrameComponentBuffers frameBuffers; //Field offset: 0x18

		public <>c__DisplayClass9_0() { }

		internal bool <ProcessMapInput>b__0(uint entityId) { }

	}

	[CompilerGenerated]
	private readonly ConfirmationWidgetPool <ConfirmationWidgetPool>k__BackingField; //Field offset: 0x50
	private Simulation _simulation; //Field offset: 0x58
	private SignalRouter _signalRouter; //Field offset: 0x60

	public virtual bool CanTargetUnits
	{
		 get { } //Length: 3
	}

	protected ConfirmationWidgetPool ConfirmationWidgetPool
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetGroundAbilityCaster(AbilityGroup abilityGroup, ConfirmationWidgetPool confirmationPool, CursorManager cursorProvider, Simulation sim, UnitManager unitManager, SignalRouter signalrouter) { }

	public virtual bool get_CanTargetUnits() { }

	[CompilerGenerated]
	protected ConfirmationWidgetPool get_ConfirmationWidgetPool() { }

	public virtual CasterInputResult ProcessMapInput(UnitSelectionSet selectionSet, Vector3 position, bool previewOnly) { }

	public virtual CasterInputResult ProcessPointerInput(UnitSelectionSet selectionSet, Vector2 position, bool previewOnly) { }

}

