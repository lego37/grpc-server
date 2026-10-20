namespace Doozy.Runtime.Reactor.Animations;

public class ColorAnimation : ReactorAnimation
{
	[CompilerGenerated]
	private ReactorColorTarget <colorTarget>k__BackingField; //Field offset: 0x40
	[SerializeField]
	private ColorTargetReaction Animation; //Field offset: 0x48
	[SerializeField]
	private bool UseCustomStartValue; //Field offset: 0x50
	[SerializeField]
	private Color CustomStartValue; //Field offset: 0x54

	public ColorTargetReaction animation
	{
		 get { } //Length: 186
	}

	public private ReactorColorTarget colorTarget
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public Color customStartValue
	{
		 get { } //Length: 11
		 set { } //Length: 127
	}

	public virtual bool hasTarget
	{
		 get { } //Length: 202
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

	public Color startColor
	{
		 get { } //Length: 51
		 set { } //Length: 42
	}

	public bool useCustomStartValue
	{
		 get { } //Length: 5
		 set { } //Length: 322
	}

	public ColorAnimation(ReactorColorTarget target = null) { }

	public virtual void Finish() { }

	public ColorTargetReaction get_animation() { }

	[CompilerGenerated]
	public ReactorColorTarget get_colorTarget() { }

	public Color get_customStartValue() { }

	public virtual bool get_hasTarget() { }

	public virtual bool get_inLoopDelay() { }

	public virtual bool get_inStartDelay() { }

	public virtual bool get_isActive() { }

	public virtual bool get_isEnabled() { }

	public virtual bool get_isIdle() { }

	public virtual bool get_isPaused() { }

	public virtual bool get_isPlaying() { }

	public Color get_startColor() { }

	public bool get_useCustomStartValue() { }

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

	[CompilerGenerated]
	private void set_colorTarget(ReactorColorTarget value) { }

	public void set_customStartValue(Color value) { }

	public void set_startColor(Color value) { }

	public void set_useCustomStartValue(bool value) { }

	public virtual void SetProgressAt(float targetProgress) { }

	public void SetTarget(ReactorColorTarget target) { }

	public virtual void Stop() { }

	public virtual void StopAllReactionsOnTarget() { }

	protected virtual void UnregisterOnFinishCallbacks() { }

	protected virtual void UnregisterOnPlayCallbacks() { }

	protected virtual void UnregisterOnStopCallbacks() { }

	public virtual void UpdateValues() { }

}

