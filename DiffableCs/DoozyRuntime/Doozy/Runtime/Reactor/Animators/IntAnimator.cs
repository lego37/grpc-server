namespace Doozy.Runtime.Reactor.Animators;

[AddComponentMenu("Reactor/Animators/Int Animator")]
public class IntAnimator : ReflectedValueAnimator
{
	public ReflectedInt ValueTarget; //Field offset: 0x40
	[SerializeField]
	private IntAnimation Animation; //Field offset: 0x48

	public IntAnimation animation
	{
		 get { } //Length: 263
	}

	public bool isValid
	{
		 get { } //Length: 42
	}

	public IntAnimator() { }

	public virtual void Finish() { }

	public IntAnimation get_animation() { }

	public bool get_isValid() { }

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

	public void SetTarget(ReflectedInt reflectedValue) { }

	public virtual void SetTarget(object reflectedValue) { }

	public virtual void Stop() { }

	public virtual void UpdateSettings() { }

	public virtual void UpdateValues() { }

}

