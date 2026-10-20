namespace Uncapped.ObjectiveFramework;

public class TutorialTargetPopup
{
	[CompilerGenerated]
	private sealed class <ConditionalCoroutine>d__7 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public TutorialTargetPopup <>4__this; //Field offset: 0x18

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <ConditionalCoroutine>d__7(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[SerializeReference]
	public List<TargetedPopupUITrigger> TargetPopupList; //Field offset: 0x10
	private TargetedPopupUIDependencies _dependencies; //Field offset: 0x18
	private CoroutineHandle _conditionalCoroutine; //Field offset: 0x20
	private bool _gameStarted; //Field offset: 0x24

	public TutorialTargetPopup() { }

	public void CleanUp() { }

	[IteratorStateMachine(typeof(<ConditionalCoroutine>d__7))]
	protected IEnumerator<Single> ConditionalCoroutine() { }

	public void Init(ObjectiveOwner owner, IGameDependenciesProvider gameDeps, IMenuDependenciesProvider menuDeps, Camera camera, Canvas rootCanvas) { }

	private void OnGameIntroComplete(GameIntroCompletedSignal _) { }

}

