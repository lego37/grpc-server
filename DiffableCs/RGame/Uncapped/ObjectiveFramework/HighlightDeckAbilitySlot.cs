namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class HighlightDeckAbilitySlot : WaitUnit
{
	[CompilerGenerated]
	private sealed class <Await>d__22 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HighlightDeckAbilitySlot <>4__this; //Field offset: 0x20
		public Flow flow; //Field offset: 0x28
		private MenuObjectiveOwner <objectiveOwner>5__2; //Field offset: 0x30
		private EditDeckVM <editDeck>5__3; //Field offset: 0x38
		private MenuObjectiveStepDefinition <definition>5__4; //Field offset: 0x40
		private MenuObjectiveStepDefinition <dragDefinition>5__5; //Field offset: 0x48
		private int <abilitySlot>5__6; //Field offset: 0x50
		private int <newSlot>5__7; //Field offset: 0x54
		private RectTransform <newSlotTransform>5__8; //Field offset: 0x58
		private RectTransform <targetSlotTransform>5__9; //Field offset: 0x60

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
		public <Await>d__22(int <>1__state) { }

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
	private ValueInput <Ability>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private ValueInput <StepDefinition>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private ValueInput <DragStepDefinition>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private ValueOutput <Success>k__BackingField; //Field offset: 0xB8
	private UIObject _highlighter; //Field offset: 0xC0
	private UIObject _highlighterNoText; //Field offset: 0xC8
	private bool _success; //Field offset: 0xD0
	private bool _deckChanged; //Field offset: 0xD1
	private bool _screenChanged; //Field offset: 0xD2
	private bool _isDragging; //Field offset: 0xD3

	public private ValueInput Ability
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput DragStepDefinition
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput StepDefinition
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

	public HighlightDeckAbilitySlot() { }

	[IteratorStateMachine(typeof(<Await>d__22))]
	protected virtual IEnumerator Await(Flow flow) { }

	private void DeckChanged() { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ValueInput get_Ability() { }

	[CompilerGenerated]
	public ValueInput get_DragStepDefinition() { }

	[CompilerGenerated]
	public ValueInput get_StepDefinition() { }

	[CompilerGenerated]
	public ValueOutput get_Success() { }

	private bool GetSuccess(Flow flow) { }

	private void HandleNavigationBackSignal(UIBackSignal _) { }

	private void HandleNavigationCompleteSignal(UIFlowGraphNavigationCompleteSignal _) { }

	private void OnDragAndDropCompleted(DragPreviewVM _, DropTargetVM target) { }

	private void OnDragCancelled(DragPreviewVM _) { }

	private void OnDragStarted(DragPreviewVM _) { }

	[CompilerGenerated]
	private void set_Ability(ValueInput value) { }

	[CompilerGenerated]
	private void set_DragStepDefinition(ValueInput value) { }

	[CompilerGenerated]
	private void set_StepDefinition(ValueInput value) { }

	[CompilerGenerated]
	private void set_Success(ValueOutput value) { }

}

