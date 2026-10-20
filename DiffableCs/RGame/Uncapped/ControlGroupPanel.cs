namespace Uncapped;

public class ControlGroupPanel : UIObject, IInjectGameDependencies, ICreateHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, ControlGroup> <>9__24_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal ControlGroup <.ctor>b__24_0(int i) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public LocalArmyChangedSignal signal; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		internal bool <OnLocalArmyChanged>b__0(Unit unit) { }

	}

	public const int NumControlGroups = 5; //Field offset: 0x0
	public const int NumControlGroupButtons = 1; //Field offset: 0x0
	private ControlGroup[] _controlGroups; //Field offset: 0x38
	private SelectHQButton _selectHQButton; //Field offset: 0x40
	private ControlGroupButtonAction[] _controlGroupButtons; //Field offset: 0x48
	private UnitManager _unitManager; //Field offset: 0x50
	private Simulation _simulation; //Field offset: 0x58
	private SignalRouter _signalRouter; //Field offset: 0x60

	public AbstractBindButtonToInputAction SelectAllUnit
	{
		 get { } //Length: 39
	}

	public AbstractBindButtonToInputAction SelectHQButton
	{
		 get { } //Length: 5
	}

	public ControlGroupPanel() { }

	[CompilerGenerated]
	private int <AssignToControlGroup>b__21_0(uint unit) { }

	public void AssignToControlGroup(ISet<UInt32> entities, int newControlGroupId, bool replaceExistingContents) { }

	public void ClearAllGroups() { }

	public AbstractBindButtonToInputAction get_SelectAllUnit() { }

	public AbstractBindButtonToInputAction get_SelectHQButton() { }

	public int GetControlGroupId(uint unitEntity) { }

	public IReadOnlyUnitSelectionSet GetControlGroupUnits(int controlGroupId) { }

	public virtual void Initialize() { }

	private void OnLocalArmyChanged(LocalArmyChangedSignal signal) { }

	public virtual void Release() { }

	private void SimEvent_SimulationShutdown(object sender, SimulationShutdownEventArgs e) { }

	private void ToggleButtons(bool state) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private void WaitForPlayerReadyToEnableButtons(object sender, FrameUpdatedEventArgs args) { }

}

