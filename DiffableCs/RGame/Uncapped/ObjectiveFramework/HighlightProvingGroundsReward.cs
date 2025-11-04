namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class HighlightProvingGroundsReward : WaitUnit
{
	[CompilerGenerated]
	private sealed class <Await>d__16 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HighlightProvingGroundsReward <>4__this; //Field offset: 0x20
		public Flow flow; //Field offset: 0x28
		private MenuObjectiveOwner <objectiveOwner>5__2; //Field offset: 0x30
		private DateTime <currentTime>5__3; //Field offset: 0x38
		private float <waitTime>5__4; //Field offset: 0x40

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
	private ValueInput <WaitTime>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private ValueInput <RewardHighlightDefinition>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private ValueInput <BackHighlightDefinition>k__BackingField; //Field offset: 0xB0
	[DoNotSerialize]
	public ValueOutput Success; //Field offset: 0xB8
	private UIObject _instance; //Field offset: 0xC0
	private bool _success; //Field offset: 0xC8
	private bool _onProvingGroundsScreen; //Field offset: 0xC9

	public private ValueInput BackHighlightDefinition
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput RewardHighlightDefinition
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

	public HighlightProvingGroundsReward() { }

	[IteratorStateMachine(typeof(<Await>d__16))]
	protected virtual IEnumerator Await(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ValueInput get_BackHighlightDefinition() { }

	[CompilerGenerated]
	public ValueInput get_RewardHighlightDefinition() { }

	[CompilerGenerated]
	public ValueInput get_WaitTime() { }

	private bool GetSuccess(Flow flow) { }

	private void HandleNavigationBackSignal(UIBackSignal _) { }

	private void HandleNavigationCompleteSignal(UIFlowGraphNavigationCompleteSignal _) { }

	[CompilerGenerated]
	private void set_BackHighlightDefinition(ValueInput value) { }

	[CompilerGenerated]
	private void set_RewardHighlightDefinition(ValueInput value) { }

	[CompilerGenerated]
	private void set_WaitTime(ValueInput value) { }

}

