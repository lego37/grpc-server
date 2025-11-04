namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class HighlightAbilityFromUnitSelect : WaitUnit
{
	[CompilerGenerated]
	private sealed class <Await>d__30 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HighlightAbilityFromUnitSelect <>4__this; //Field offset: 0x20
		public Flow flow; //Field offset: 0x28
		private MenuObjectiveOwner <objectiveOwner>5__2; //Field offset: 0x30
		private MenuObjectiveStepDefinition <abilityStepDef>5__3; //Field offset: 0x38
		private SelectDeckUnitVM <selectUnit>5__4; //Field offset: 0x40
		private float <waitTime>5__5; //Field offset: 0x48
		private DateTime <currentTime>5__6; //Field offset: 0x50

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <Await>d__30(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private ValueInput <UnitType>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private ValueInput <AbilityStepDefinition>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private ValueInput <WaitTime>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private ValueOutput <Success>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private ValueOutput <BackToUnitSelect>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private ValueOutput <TargetUnitEquipped>k__BackingField; //Field offset: 0xC8
	private bool _success; //Field offset: 0xD0
	private bool _backToUnitSelect; //Field offset: 0xD1
	private bool _onSelectUnitScreen; //Field offset: 0xD2
	private bool _targetUnitEquipped; //Field offset: 0xD3
	private IntKey<UnitType> _unitType; //Field offset: 0xD4
	private UIObject _abilityHighlighter; //Field offset: 0xD8

	public private ValueInput AbilityStepDefinition
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueOutput BackToUnitSelect
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueOutput Success
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueOutput TargetUnitEquipped
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput UnitType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput WaitTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public HighlightAbilityFromUnitSelect() { }

	[IteratorStateMachine(typeof(<Await>d__30))]
	protected virtual IEnumerator Await(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ValueInput get_AbilityStepDefinition() { }

	[CompilerGenerated]
	public ValueOutput get_BackToUnitSelect() { }

	[CompilerGenerated]
	public ValueOutput get_Success() { }

	[CompilerGenerated]
	public ValueOutput get_TargetUnitEquipped() { }

	[CompilerGenerated]
	public ValueInput get_UnitType() { }

	[CompilerGenerated]
	public ValueInput get_WaitTime() { }

	private bool GetBackToUnitSelect(Flow flow) { }

	private bool GetSuccess(Flow flow) { }

	private bool GetTargetUnitEquipped(Flow flow) { }

	private void HandleDeckChangeEvent(DeckChangedEvent signal) { }

	private void HandleNavigationBackSignal(UIBackSignal _) { }

	private void HandleNavigationCompleteSignal(UIFlowGraphNavigationCompleteSignal _) { }

	[CompilerGenerated]
	private void set_AbilityStepDefinition(ValueInput value) { }

	[CompilerGenerated]
	private void set_BackToUnitSelect(ValueOutput value) { }

	[CompilerGenerated]
	private void set_Success(ValueOutput value) { }

	[CompilerGenerated]
	private void set_TargetUnitEquipped(ValueOutput value) { }

	[CompilerGenerated]
	private void set_UnitType(ValueInput value) { }

	[CompilerGenerated]
	private void set_WaitTime(ValueInput value) { }

}

