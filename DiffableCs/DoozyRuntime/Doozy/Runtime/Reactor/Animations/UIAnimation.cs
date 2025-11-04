namespace Doozy.Runtime.Reactor.Animations;

public class UIAnimation : ReactorAnimation
{
	[CompilerGenerated]
	private RectTransform <rectTransform>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private CanvasGroup <canvasGroup>k__BackingField; //Field offset: 0x48
	[SerializeField]
	private UIAnimationType AnimationType; //Field offset: 0x50
	public UIMoveReaction Move; //Field offset: 0x58
	public UIRotateReaction Rotate; //Field offset: 0x60
	public UIScaleReaction Scale; //Field offset: 0x68
	public UIFadeReaction Fade; //Field offset: 0x70
	public Action OnLoopCallback; //Field offset: 0x78
	private ReactionLoopCallback _cachedHandleOnLoop; //Field offset: 0x80
	private Reaction _firstLoopingReaction; //Field offset: 0x88

	public UIAnimationType animationType
	{
		 get { } //Length: 4
		 set { } //Length: 32
	}

	public internal CanvasGroup canvasGroup
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	private ReactionLoopCallback HandleOnLoop
	{
		private get { } //Length: 212
	}

	public virtual bool hasTarget
	{
		 get { } //Length: 202
	}

	public virtual bool inLoopDelay
	{
		 get { } //Length: 92
	}

	public virtual bool inStartDelay
	{
		 get { } //Length: 92
	}

	public virtual bool isActive
	{
		 get { } //Length: 130
	}

	public virtual bool isEnabled
	{
		 get { } //Length: 80
	}

	public virtual bool isIdle
	{
		 get { } //Length: 90
	}

	public virtual bool isPaused
	{
		 get { } //Length: 92
	}

	public virtual bool isPlaying
	{
		 get { } //Length: 82
	}

	public internal RectTransform rectTransform
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	public float startAlpha
	{
		 get { } //Length: 31
		 set { } //Length: 60
	}

	public Vector3 startPosition
	{
		 get { } //Length: 47
		 set { } //Length: 73
	}

	public Vector3 startRotation
	{
		 get { } //Length: 47
		 set { } //Length: 73
	}

	public Vector3 startScale
	{
		 get { } //Length: 47
		 set { } //Length: 73
	}

	public UIAnimation(RectTransform targetRectTransform, CanvasGroup targetCanvasGroup = null) { }

	public virtual void Finish() { }

	public UIAnimationType get_animationType() { }

	[CompilerGenerated]
	public CanvasGroup get_canvasGroup() { }

	private ReactionLoopCallback get_HandleOnLoop() { }

	public virtual bool get_hasTarget() { }

	public virtual bool get_inLoopDelay() { }

	public virtual bool get_inStartDelay() { }

	public virtual bool get_isActive() { }

	public virtual bool get_isEnabled() { }

	public virtual bool get_isIdle() { }

	public virtual bool get_isPaused() { }

	public virtual bool get_isPlaying() { }

	[CompilerGenerated]
	public RectTransform get_rectTransform() { }

	public float get_startAlpha() { }

	public Vector3 get_startPosition() { }

	public Vector3 get_startRotation() { }

	public Vector3 get_startScale() { }

	public float GetDuration() { }

	public float GetStartDelay() { }

	public float GetTotalDuration() { }

	public void Initialize() { }

	private void InvokeOnLoop(Reaction triggeringReaction) { }

	public virtual void Pause() { }

	public virtual void Play(bool inReverse = false) { }

	public virtual void PlayFromProgress(float fromProgress) { }

	public virtual void PlayFromToProgress(float fromProgress, float toProgress) { }

	public virtual void PlayToProgress(float toProgress) { }

	public virtual void Recycle() { }

	protected virtual void RegisterCallbacks() { }

	public void RegisterOnLoopCallback() { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual void Resume() { }

	public virtual void Reverse() { }

	public virtual void Rewind() { }

	public void set_animationType(UIAnimationType value) { }

	[CompilerGenerated]
	internal void set_canvasGroup(CanvasGroup value) { }

	[CompilerGenerated]
	internal void set_rectTransform(RectTransform value) { }

	public void set_startAlpha(float value) { }

	public void set_startPosition(Vector3 value) { }

	public void set_startRotation(Vector3 value) { }

	public void set_startScale(Vector3 value) { }

	public virtual void SetProgressAt(float targetProgress) { }

	public void SetTarget(RectTransform targetRectTransform, CanvasGroup targetCanvasGroup = null) { }

	public virtual void Stop() { }

	public virtual void StopAllReactionsOnTarget() { }

	protected virtual void UnregisterOnFinishCallbacks() { }

	protected virtual void UnregisterOnPlayCallbacks() { }

	protected virtual void UnregisterOnStopCallbacks() { }

	public virtual void UpdateValues() { }

}

