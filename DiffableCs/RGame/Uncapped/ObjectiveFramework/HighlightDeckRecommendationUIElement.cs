namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class HighlightDeckRecommendationUIElement : WaitUnit
{
	[CompilerGenerated]
	private sealed class <Await>d__16 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HighlightDeckRecommendationUIElement <>4__this; //Field offset: 0x20
		public Flow flow; //Field offset: 0x28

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
		public <Await>d__16(int <>1__state) { }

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
	private ValueInput <HighlightTarget>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private ValueInput <StepDefinition>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private ValueInput <Mandatory>k__BackingField; //Field offset: 0xB0
	[DoNotSerialize]
	public ValueOutput Instance; //Field offset: 0xB8
	[DoNotSerialize]
	public ValueOutput Success; //Field offset: 0xC0
	private UIObject _instance; //Field offset: 0xC8
	private bool _success; //Field offset: 0xD0

	public private ValueInput HighlightTarget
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

	public private ValueInput StepDefinition
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public HighlightDeckRecommendationUIElement() { }

	[IteratorStateMachine(typeof(<Await>d__16))]
	protected virtual IEnumerator Await(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ValueInput get_HighlightTarget() { }

	[CompilerGenerated]
	public ValueInput get_Mandatory() { }

	[CompilerGenerated]
	public ValueInput get_StepDefinition() { }

	private UIObject GetInstance(Flow flow) { }

	private bool GetSuccess(Flow flow) { }

	[CompilerGenerated]
	private void set_HighlightTarget(ValueInput value) { }

	[CompilerGenerated]
	private void set_Mandatory(ValueInput value) { }

	[CompilerGenerated]
	private void set_StepDefinition(ValueInput value) { }

}

