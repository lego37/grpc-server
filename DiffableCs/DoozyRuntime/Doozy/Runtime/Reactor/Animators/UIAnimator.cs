namespace Doozy.Runtime.Reactor.Animators;

[AddComponentMenu("Reactor/Animators/UI Animator")]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasGroup))]
public class UIAnimator : ReactorAnimator
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass42_0
	{
		public UIAnimator <>4__this; //Field offset: 0x10
		public PlayDirection playDirection; //Field offset: 0x18

		public <>c__DisplayClass42_0() { }

		internal void <Play>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass43_0
	{
		public UIAnimator <>4__this; //Field offset: 0x10
		public bool inReverse; //Field offset: 0x18

		public <>c__DisplayClass43_0() { }

		internal void <Play>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass54_0
	{
		public UIAnimator <>4__this; //Field offset: 0x10
		public float toProgress; //Field offset: 0x18

		public <>c__DisplayClass54_0() { }

		internal void <PlayToProgress>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass55_0
	{
		public UIAnimator <>4__this; //Field offset: 0x10
		public float fromProgress; //Field offset: 0x18

		public <>c__DisplayClass55_0() { }

		internal void <PlayFromProgress>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass56_0
	{
		public UIAnimator <>4__this; //Field offset: 0x10
		public float fromProgress; //Field offset: 0x18
		public float toProgress; //Field offset: 0x1C

		public <>c__DisplayClass56_0() { }

		internal void <PlayFromToProgress>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass65_0
	{
		public UIAnimator <>4__this; //Field offset: 0x10
		public float targetProgress; //Field offset: 0x18

		public <>c__DisplayClass65_0() { }

		internal void <SetProgressAt>b__0() { }

	}

	private CanvasGroup m_CanvasGroup; //Field offset: 0x40
	private RectTransform m_RectTransform; //Field offset: 0x48
	[SerializeField]
	private UIAnimation Animation; //Field offset: 0x50
	[CompilerGenerated]
	private bool <isInLayoutGroup>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private Vector3 <localPosition>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private UIBehaviourHandler <uiBehaviourHandler>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private bool <updateStartPositionInLateUpdate>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private float <lastMoveAnimationProgress>k__BackingField; //Field offset: 0x74
	public Action<Boolean> OnPlay; //Field offset: 0x78
	public Action OnLoop; //Field offset: 0x80

	public UIAnimation animation
	{
		 get { } //Length: 217
	}

	public CanvasGroup canvasGroup
	{
		 get { } //Length: 340
	}

	private bool isInLayoutGroup
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private float lastMoveAnimationProgress
	{
		[CompilerGenerated]
		private get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	private Vector3 localPosition
	{
		[CompilerGenerated]
		private get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public RectTransform rectTransform
	{
		 get { } //Length: 340
	}

	private UIBehaviourHandler uiBehaviourHandler
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private bool updateStartPositionInLateUpdate
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public UIAnimator() { }

	[CompilerGenerated]
	private void <Finish>b__58_0() { }

	[CompilerGenerated]
	private void <Pause>b__61_0() { }

	[CompilerGenerated]
	private void <Resume>b__62_0() { }

	[CompilerGenerated]
	private void <Reverse>b__59_0() { }

	[CompilerGenerated]
	private void <Rewind>b__60_0() { }

	[CompilerGenerated]
	private void <SetProgressAtOne>b__63_0() { }

	[CompilerGenerated]
	private void <SetProgressAtZero>b__64_0() { }

	[CompilerGenerated]
	private void <Stop>b__57_0() { }

	protected virtual void Awake() { }

	public virtual void Finish() { }

	public UIAnimation get_animation() { }

	public CanvasGroup get_canvasGroup() { }

	[CompilerGenerated]
	private bool get_isInLayoutGroup() { }

	[CompilerGenerated]
	private float get_lastMoveAnimationProgress() { }

	[CompilerGenerated]
	private Vector3 get_localPosition() { }

	public RectTransform get_rectTransform() { }

	[CompilerGenerated]
	private UIBehaviourHandler get_uiBehaviourHandler() { }

	[CompilerGenerated]
	private bool get_updateStartPositionInLateUpdate() { }

	public virtual float GetDuration() { }

	public virtual float GetStartDelay() { }

	public virtual float GetTotalDuration() { }

	public virtual void InitializeAnimator() { }

	private void InvokeOnLoop() { }

	private void LateUpdate() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	private void OnRectTransformDimensionsChange() { }

	public virtual void Pause() { }

	public virtual void Play(bool inReverse = false) { }

	public virtual void Play(PlayDirection playDirection) { }

	private void PlayAnimation(bool inReverse = false) { }

	public void PlayEnableBehaviourAnimations() { }

	public virtual void PlayFromProgress(float fromProgress) { }

	public virtual void PlayFromToProgress(float fromProgress, float toProgress) { }

	public virtual void PlayToProgress(float toProgress) { }

	protected virtual void Recycle() { }

	private void RefreshLayout() { }

	private void ResetAnimation() { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual void Resume() { }

	public virtual void Reverse() { }

	public virtual void Rewind() { }

	[CompilerGenerated]
	private void set_isInLayoutGroup(bool value) { }

	[CompilerGenerated]
	private void set_lastMoveAnimationProgress(float value) { }

	[CompilerGenerated]
	private void set_localPosition(Vector3 value) { }

	[CompilerGenerated]
	private void set_uiBehaviourHandler(UIBehaviourHandler value) { }

	[CompilerGenerated]
	private void set_updateStartPositionInLateUpdate(bool value) { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	public virtual void SetProgressAt(float targetProgress) { }

	public virtual void SetProgressAtOne() { }

	public virtual void SetProgressAtZero() { }

	public void SetStartAlpha(float value) { }

	public void SetStartPosition(Vector3 value) { }

	public void SetStartRotation(Vector3 value) { }

	public void SetStartScale(Vector3 value) { }

	public void SetTarget(RectTransform targetRectTransform, CanvasGroup targetCanvasGroup = null) { }

	public virtual void SetTarget(object target) { }

	public virtual void Stop() { }

	private void UpdateLayout() { }

	public virtual void UpdateSettings() { }

	public void UpdateStartPosition() { }

	public virtual void UpdateValues() { }

}

