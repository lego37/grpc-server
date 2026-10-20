namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class WaitForScreenTransition : WaitUnit
{
	[CompilerGenerated]
	private sealed class <Await>d__15 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Flow flow; //Field offset: 0x20
		public WaitForScreenTransition <>4__this; //Field offset: 0x28
		private MenuObjectiveOwner <objectiveOwner>5__2; //Field offset: 0x30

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
		public <Await>d__15(int <>1__state) { }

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
	private ValueInput <TargetScreen>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private ValueOutput <HasReachedTarget>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private ValueOutput <ScreenReached>k__BackingField; //Field offset: 0xB0
	private IntKey<UIPrefabType> _newRoot; //Field offset: 0xB8
	private IntKey<UIPrefabType> _targetScreen; //Field offset: 0xBC
	private bool _screenChanged; //Field offset: 0xC0

	public private ValueOutput HasReachedTarget
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueOutput ScreenReached
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput TargetScreen
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public WaitForScreenTransition() { }

	[IteratorStateMachine(typeof(<Await>d__15))]
	protected virtual IEnumerator Await(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ValueOutput get_HasReachedTarget() { }

	[CompilerGenerated]
	public ValueOutput get_ScreenReached() { }

	[CompilerGenerated]
	public ValueInput get_TargetScreen() { }

	private uint GetScreenReached(Flow flow) { }

	private void HandleNavigationCompleteSignal(UIFlowGraphNavigationCompleteSignal signal) { }

	private bool IsTargetReached(Flow flow) { }

	[CompilerGenerated]
	private void set_HasReachedTarget(ValueOutput value) { }

	[CompilerGenerated]
	private void set_ScreenReached(ValueOutput value) { }

	[CompilerGenerated]
	private void set_TargetScreen(ValueInput value) { }

}

