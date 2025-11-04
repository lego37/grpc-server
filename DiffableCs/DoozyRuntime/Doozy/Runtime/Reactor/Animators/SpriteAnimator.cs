namespace Doozy.Runtime.Reactor.Animators;

[AddComponentMenu("Reactor/Animators/Sprite Animator")]
public class SpriteAnimator : ReactorAnimator
{
	[SerializeField]
	private ReactorSpriteTarget SpriteTarget; //Field offset: 0x40
	[SerializeField]
	private SpriteAnimation Animation; //Field offset: 0x48

	public SpriteAnimation animation
	{
		 get { } //Length: 180
	}

	public bool hasTarget
	{
		 get { } //Length: 202
	}

	public ReactorSpriteTarget spriteTarget
	{
		 get { } //Length: 5
	}

	public SpriteAnimator() { }

	protected virtual void Awake() { }

	public void FindTarget() { }

	public virtual void Finish() { }

	public SpriteAnimation get_animation() { }

	public bool get_hasTarget() { }

	public ReactorSpriteTarget get_spriteTarget() { }

	public virtual float GetDuration() { }

	public virtual float GetStartDelay() { }

	public virtual float GetTotalDuration() { }

	public virtual void Pause() { }

	public virtual void Play(PlayDirection playDirection) { }

	public virtual void Play(bool inReverse = false) { }

	public virtual void PlayFromProgress(float fromProgress) { }

	public virtual void PlayFromToProgress(float fromProgress, float toProgress) { }

	public virtual void PlayToProgress(float toProgress) { }

	protected virtual void Recycle() { }

	private void ResetAnimation() { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual void Resume() { }

	public virtual void Reverse() { }

	public virtual void Rewind() { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	public virtual void SetProgressAt(float targetProgress) { }

	public virtual void SetProgressAtOne() { }

	public virtual void SetProgressAtZero() { }

	public virtual void SetTarget(object target) { }

	public void SetTarget(ReactorSpriteTarget target) { }

	public virtual void Stop() { }

	public virtual void UpdateSettings() { }

	public virtual void UpdateValues() { }

}

