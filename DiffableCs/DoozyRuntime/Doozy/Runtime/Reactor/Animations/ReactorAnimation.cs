namespace Doozy.Runtime.Reactor.Animations;

public abstract class ReactorAnimation
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_0
	{
		public ReactorAnimation <>4__this; //Field offset: 0x10
		public float targetProgress; //Field offset: 0x18

		public <>c__DisplayClass45_0() { }

		internal void <SetProgressAt>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass46_0
	{
		public ReactorAnimation <>4__this; //Field offset: 0x10
		public float toProgress; //Field offset: 0x18

		public <>c__DisplayClass46_0() { }

		internal void <PlayToProgress>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass47_0
	{
		public ReactorAnimation <>4__this; //Field offset: 0x10
		public float fromProgress; //Field offset: 0x18

		public <>c__DisplayClass47_0() { }

		internal void <PlayFromProgress>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_0
	{
		public ReactorAnimation <>4__this; //Field offset: 0x10
		public float fromProgress; //Field offset: 0x18
		public float toProgress; //Field offset: 0x1C

		public <>c__DisplayClass48_0() { }

		internal void <PlayFromToProgress>b__0() { }

	}

	private const int MAX_INFINITE_LOOP_COUNT = 10; //Field offset: 0x0
	public UnityEvent OnPlayCallback; //Field offset: 0x10
	public UnityEvent OnStopCallback; //Field offset: 0x18
	public UnityEvent OnFinishCallback; //Field offset: 0x20
	[CompilerGenerated]
	private int <startedReactionsCount>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <stoppedReactionsCount>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private int <finishedReactionsCount>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <onPlayInvoked>k__BackingField; //Field offset: 0x34
	private int m_InfiniteLoopCount; //Field offset: 0x38

	protected int finishedReactionsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public abstract bool hasTarget
	{
		 get { } //Length: 0
	}

	public abstract bool inLoopDelay
	{
		 get { } //Length: 0
	}

	public abstract bool inStartDelay
	{
		 get { } //Length: 0
	}

	public abstract bool isActive
	{
		 get { } //Length: 0
	}

	public abstract bool isEnabled
	{
		 get { } //Length: 0
	}

	public abstract bool isIdle
	{
		 get { } //Length: 0
	}

	public abstract bool isPaused
	{
		 get { } //Length: 0
	}

	public abstract bool isPlaying
	{
		 get { } //Length: 0
	}

	protected bool onPlayInvoked
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected int startedReactionsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected int stoppedReactionsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected ReactorAnimation() { }

	public override void Finish() { }

	[CompilerGenerated]
	protected int get_finishedReactionsCount() { }

	public abstract bool get_hasTarget() { }

	public abstract bool get_inLoopDelay() { }

	public abstract bool get_inStartDelay() { }

	public abstract bool get_isActive() { }

	public abstract bool get_isEnabled() { }

	public abstract bool get_isIdle() { }

	public abstract bool get_isPaused() { }

	public abstract bool get_isPlaying() { }

	[CompilerGenerated]
	protected bool get_onPlayInvoked() { }

	[CompilerGenerated]
	protected int get_startedReactionsCount() { }

	[CompilerGenerated]
	protected int get_stoppedReactionsCount() { }

	protected void InvokeOnFinish() { }

	protected void InvokeOnPlay() { }

	protected void InvokeOnStop() { }

	public abstract void Pause() { }

	public void Play(PlayDirection playDirection) { }

	public abstract void Play(bool inReverse = false) { }

	public override void PlayFromProgress(float fromProgress) { }

	public override void PlayFromToProgress(float fromProgress, float toProgress) { }

	public override void PlayToProgress(float toProgress) { }

	public abstract void Recycle() { }

	protected override void RegisterCallbacks() { }

	public abstract void ResetToStartValues(bool forced = false) { }

	public abstract void Resume() { }

	public abstract void Reverse() { }

	public abstract void Rewind() { }

	[CompilerGenerated]
	protected void set_finishedReactionsCount(int value) { }

	[CompilerGenerated]
	protected void set_onPlayInvoked(bool value) { }

	[CompilerGenerated]
	protected void set_startedReactionsCount(int value) { }

	[CompilerGenerated]
	protected void set_stoppedReactionsCount(int value) { }

	public override void SetProgressAt(float targetProgress) { }

	public void SetProgressAtOne() { }

	public void SetProgressAtZero() { }

	public override void Stop() { }

	public abstract void StopAllReactionsOnTarget() { }

	protected void UnregisterCallbacks() { }

	protected abstract void UnregisterOnFinishCallbacks() { }

	protected abstract void UnregisterOnPlayCallbacks() { }

	protected abstract void UnregisterOnStopCallbacks() { }

	public abstract void UpdateValues() { }

}

