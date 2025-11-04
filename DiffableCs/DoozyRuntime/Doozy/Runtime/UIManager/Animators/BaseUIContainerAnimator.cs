namespace Doozy.Runtime.UIManager.Animators;

public abstract class BaseUIContainerAnimator : BaseTargetComponentAnimator<UIContainer>
{
	[CompilerGenerated]
	private sealed class <ExecuteCommandAfterAnimatorInitialized>d__15 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BaseUIContainerAnimator <>4__this; //Field offset: 0x20
		public ShowHideExecute execute; //Field offset: 0x28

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
		public <ExecuteCommandAfterAnimatorInitialized>d__15(int <>1__state) { }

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
	private Coroutine <executeCommandCoroutine>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <reversingShow>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <reversingHide>k__BackingField; //Field offset: 0x51

	private Coroutine executeCommandCoroutine
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	protected bool reversingHide
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected bool reversingShow
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected BaseUIContainerAnimator() { }

	[CompilerGenerated]
	private bool <ExecuteCommandAfterAnimatorInitialized>b__15_0() { }

	protected virtual void ConnectToController() { }

	protected virtual void DisconnectFromController() { }

	protected override void Execute(ShowHideExecute execute) { }

	[IteratorStateMachine(typeof(<ExecuteCommandAfterAnimatorInitialized>d__15))]
	private IEnumerator ExecuteCommandAfterAnimatorInitialized(ShowHideExecute execute) { }

	[CompilerGenerated]
	private Coroutine get_executeCommandCoroutine() { }

	[CompilerGenerated]
	protected bool get_reversingHide() { }

	[CompilerGenerated]
	protected bool get_reversingShow() { }

	public abstract void Hide() { }

	public abstract void InstantHide() { }

	public abstract void InstantShow() { }

	public abstract void ReverseHide() { }

	public abstract void ReverseShow() { }

	[CompilerGenerated]
	private void set_executeCommandCoroutine(Coroutine value) { }

	[CompilerGenerated]
	protected void set_reversingHide(bool value) { }

	[CompilerGenerated]
	protected void set_reversingShow(bool value) { }

	public abstract void Show() { }

}

