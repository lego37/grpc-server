namespace Uncapped.UI;

public class BattlepassPostGameVM : ProgressionVM
{
	[CompilerGenerated]
	private sealed class <FinishClaimRewardItemAnimation>d__10 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public BattlepassPostGameVM <>4__this; //Field offset: 0x18
		public ProgressionRewardItemRuntime item; //Field offset: 0x20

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
		public <FinishClaimRewardItemAnimation>d__10(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <FinishGlitchRewardItemAnimation>d__9 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public BattlepassPostGameVM <>4__this; //Field offset: 0x18
		public ProgressionRewardItemRuntime item; //Field offset: 0x20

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
		public <FinishGlitchRewardItemAnimation>d__9(int <>1__state) { }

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

	[SerializeField]
	private ProgressBarVM _levelProgressBar; //Field offset: 0x108
	[SerializeField]
	private float _glitchAnimationPauseTime; //Field offset: 0x110
	[SerializeField]
	private float _claimAnimationPauseTime; //Field offset: 0x114
	private uint _progressBarLevel; //Field offset: 0x118
	private CoroutineHandle _itemClaimAnimationCoroutineHandle; //Field offset: 0x11C
	private CoroutineHandle _itemGlitchAnimationCoroutineHandle; //Field offset: 0x120

	public BattlepassPostGameVM() { }

	[IteratorStateMachine(typeof(<FinishClaimRewardItemAnimation>d__10))]
	private IEnumerator<Single> FinishClaimRewardItemAnimation(ProgressionRewardItemRuntime item) { }

	[IteratorStateMachine(typeof(<FinishGlitchRewardItemAnimation>d__9))]
	private IEnumerator<Single> FinishGlitchRewardItemAnimation(ProgressionRewardItemRuntime item) { }

	public void OnContinue() { }

	private void OnProgressChange(float progress) { }

	private void OnProgressionLevelUp() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void SetupProgressBarModel(float startValue, float endValue, float previousValue, float currentValue) { }

	public void UpdateLevelProgress() { }

	private void UpdateLevelProgress(uint previousLevel, float startValue, float endValue, bool isJustReached) { }

	private void UpdateLevelUpAnimationState() { }

}

