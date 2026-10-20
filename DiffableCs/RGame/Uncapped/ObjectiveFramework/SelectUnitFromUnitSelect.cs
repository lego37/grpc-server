namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class SelectUnitFromUnitSelect : WaitUnit
{
	[CompilerGenerated]
	private sealed class <Await>d__20 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SelectUnitFromUnitSelect <>4__this; //Field offset: 0x20
		public Flow flow; //Field offset: 0x28
		private MenuObjectiveOwner <objectiveOwner>5__2; //Field offset: 0x30
		private SelectDeckUnitVM <selectUnit>5__3; //Field offset: 0x38
		private MenuObjectiveStepDefinition <unitStepDef>5__4; //Field offset: 0x40
		private RectTransform <transform>5__5; //Field offset: 0x48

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
		public <Await>d__20(int <>1__state) { }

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
	private ValueInput <UnitStepDefinition>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private ValueInput <Mandatory>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private ValueOutput <Success>k__BackingField; //Field offset: 0xB8
	private bool _success; //Field offset: 0xC0
	private bool _onSelectUnitScreen; //Field offset: 0xC1
	private IntKey<UnitType> _unitType; //Field offset: 0xC4
	private UIObject _unitHighlighter; //Field offset: 0xC8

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

	public private ValueInput UnitStepDefinition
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

	public SelectUnitFromUnitSelect() { }

	[IteratorStateMachine(typeof(<Await>d__20))]
	protected virtual IEnumerator Await(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ValueInput get_Mandatory() { }

	[CompilerGenerated]
	public ValueOutput get_Success() { }

	[CompilerGenerated]
	public ValueInput get_UnitStepDefinition() { }

	[CompilerGenerated]
	public ValueInput get_UnitType() { }

	private bool GetSuccess(Flow flow) { }

	private void HandleDeckChangeEvent(DeckChangedEvent signal) { }

	private void HandleNavigationBackSignal(UIBackSignal _) { }

	private void HandleNavigationCompleteSignal(UIFlowGraphNavigationCompleteSignal _) { }

	[CompilerGenerated]
	private void set_Mandatory(ValueInput value) { }

	[CompilerGenerated]
	private void set_Success(ValueOutput value) { }

	[CompilerGenerated]
	private void set_UnitStepDefinition(ValueInput value) { }

	[CompilerGenerated]
	private void set_UnitType(ValueInput value) { }

}

