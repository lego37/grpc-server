namespace Doozy.Runtime.Reactor.Animations;

public class Vector3Animation : ReactorAnimation
{
	[CompilerGenerated]
	private ReflectedVector3 <valueTarget>k__BackingField; //Field offset: 0x40
	[SerializeField]
	private ReflectedVector3Reaction Animation; //Field offset: 0x48

	public ReflectedVector3Reaction animation
	{
		 get { } //Length: 186
	}

	public virtual bool hasTarget
	{
		 get { } //Length: 32
	}

	public virtual bool inLoopDelay
	{
		 get { } //Length: 33
	}

	public virtual bool inStartDelay
	{
		 get { } //Length: 33
	}

	public virtual bool isActive
	{
		 get { } //Length: 42
	}

	public virtual bool isEnabled
	{
		 get { } //Length: 33
	}

	public virtual bool isIdle
	{
		 get { } //Length: 33
	}

	public virtual bool isPaused
	{
		 get { } //Length: 33
	}

	public virtual bool isPlaying
	{
		 get { } //Length: 33
	}

	public Vector3 startValue
	{
		 get { } //Length: 62
		 set { } //Length: 86
	}

	public private ReflectedVector3 valueTarget
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public Vector3Animation(ReflectedVector3 reflectedFloat) { }

	public virtual void Finish() { }

	public ReflectedVector3Reaction get_animation() { }

	public virtual bool get_hasTarget() { }

	public virtual bool get_inLoopDelay() { }

	public virtual bool get_inStartDelay() { }

	public virtual bool get_isActive() { }

	public virtual bool get_isEnabled() { }

	public virtual bool get_isIdle() { }

	public virtual bool get_isPaused() { }

	public virtual bool get_isPlaying() { }

	public Vector3 get_startValue() { }

	[CompilerGenerated]
	public ReflectedVector3 get_valueTarget() { }

	public void Initialize() { }

	public virtual void Pause() { }

	public virtual void Play(bool inReverse = false) { }

	public virtual void PlayFromProgress(float fromProgress) { }

	public virtual void PlayFromToProgress(float fromProgress, float toProgress) { }

	public virtual void PlayToProgress(float toProgress) { }

	public virtual void Recycle() { }

	protected virtual void RegisterCallbacks() { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual void Resume() { }

	public virtual void Reverse() { }

	public virtual void Rewind() { }

	public void set_startValue(Vector3 value) { }

	[CompilerGenerated]
	private void set_valueTarget(ReflectedVector3 value) { }

	public virtual void SetProgressAt(float targetProgress) { }

	public void SetTarget(ReflectedVector3 target) { }

	public virtual void Stop() { }

	public virtual void StopAllReactionsOnTarget() { }

	protected virtual void UnregisterOnFinishCallbacks() { }

	protected virtual void UnregisterOnPlayCallbacks() { }

	protected virtual void UnregisterOnStopCallbacks() { }

	public virtual void UpdateValues() { }

}

