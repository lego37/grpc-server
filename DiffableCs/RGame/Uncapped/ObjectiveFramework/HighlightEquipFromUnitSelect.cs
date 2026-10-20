namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class HighlightEquipFromUnitSelect : WaitUnit
{
	[CompilerGenerated]
	private sealed class <Await>d__25 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HighlightEquipFromUnitSelect <>4__this; //Field offset: 0x20
		public Flow flow; //Field offset: 0x28
		private MenuObjectiveOwner <objectiveOwner>5__2; //Field offset: 0x30
		private MenuObjectiveStepDefinition <equipStepDef>5__3; //Field offset: 0x38
		private SelectDeckUnitVM <selectUnit>5__4; //Field offset: 0x40
		private SelectUnitEquipButtonAccessor <equipButton>5__5; //Field offset: 0x48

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
		public <Await>d__25(int <>1__state) { }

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
	private ValueInput <EquipStepDefinition>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private ValueInput <Mandatory>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private ValueOutput <Success>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private ValueOutput <BackToUnitSelect>k__BackingField; //Field offset: 0xC0
	private bool _success; //Field offset: 0xC8
	private bool _backToUnitSelect; //Field offset: 0xC9
	private bool _onSelectUnitScreen; //Field offset: 0xCA
	private IntKey<UnitType> _unitType; //Field offset: 0xCC
	private UIObject _equipHighlighter; //Field offset: 0xD0

	public private ValueOutput BackToUnitSelect
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput EquipStepDefinition
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput Mandatory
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

	public private ValueInput UnitType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public HighlightEquipFromUnitSelect() { }

	[IteratorStateMachine(typeof(<Await>d__25))]
	protected virtual IEnumerator Await(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ValueOutput get_BackToUnitSelect() { }

	[CompilerGenerated]
	public ValueInput get_EquipStepDefinition() { }

	[CompilerGenerated]
	public ValueInput get_Mandatory() { }

	[CompilerGenerated]
	public ValueOutput get_Success() { }

	[CompilerGenerated]
	public ValueInput get_UnitType() { }

	private bool GetBackToUnitSelect(Flow flow) { }

	private bool GetSuccess(Flow flow) { }

	private void HandleDeckChangeEvent(DeckChangedEvent signal) { }

	private void HandleNavigationBackSignal(UIBackSignal _) { }

	private void HandleNavigationCompleteSignal(UIFlowGraphNavigationCompleteSignal _) { }

	[CompilerGenerated]
	private void set_BackToUnitSelect(ValueOutput value) { }

	[CompilerGenerated]
	private void set_EquipStepDefinition(ValueInput value) { }

	[CompilerGenerated]
	private void set_Mandatory(ValueInput value) { }

	[CompilerGenerated]
	private void set_Success(ValueOutput value) { }

	[CompilerGenerated]
	private void set_UnitType(ValueInput value) { }

}

