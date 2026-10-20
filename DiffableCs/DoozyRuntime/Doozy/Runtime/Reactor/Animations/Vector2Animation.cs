namespace Doozy.Runtime.Reactor.Animations;

public class Vector2Animation : ReactorAnimation
{
	[CompilerGenerated]
	private ReflectedVector2 <valueTarget>k__BackingField; //Field offset: 0x40
	[SerializeField]
	private ReflectedVector2Reaction Animation; //Field offset: 0x48

	public ReflectedVector2Reaction animation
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

	public Vector2 startValue
	{
		 get { } //Length: 50
		 set { } //Length: 91
	}

	public private ReflectedVector2 valueTarget
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public Vector2Animation(ReflectedVector2 reflectedFloat) { }

	public virtual void Finish() { }

	public ReflectedVector2Reaction get_animation() { }

	public virtual bool get_hasTarget() { }

	public virtual bool get_inLoopDelay() { }

	public virtual bool get_inStartDelay() { }

	public virtual bool get_isActive() { }

	public virtual bool get_isEnabled() { }

	public virtual bool get_isIdle() { }

	public virtual bool get_isPaused() { }

	public virtual bool get_isPlaying() { }

	public Vector2 get_startValue() { }

	[CompilerGenerated]
	public ReflectedVector2 get_valueTarget() { }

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

	public void set_startValue(Vector2 value) { }

	[CompilerGenerated]
	private void set_valueTarget(ReflectedVector2 value) { }

	public virtual void SetProgressAt(float targetProgress) { }

	public void SetTarget(ReflectedVector2 target) { }

	public virtual void Stop() { }

	public virtual void StopAllReactionsOnTarget() { }

	protected virtual void UnregisterOnFinishCallbacks() { }

	protected virtual void UnregisterOnPlayCallbacks() { }

	protected virtual void UnregisterOnStopCallbacks() { }

	public virtual void UpdateValues() { }

}

