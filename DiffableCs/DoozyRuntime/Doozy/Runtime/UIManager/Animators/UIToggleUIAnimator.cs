namespace Doozy.Runtime.UIManager.Animators;

[AddComponentMenu("UI/Components/Animators/UIToggle UIAnimator")]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasGroup))]
public class UIToggleUIAnimator : BaseUIToggleAnimator
{
	private CanvasGroup m_CanvasGroup; //Field offset: 0x50
	[SerializeField]
	private UIAnimation OnAnimation; //Field offset: 0x58
	[SerializeField]
	private UIAnimation OffAnimation; //Field offset: 0x60
	[CompilerGenerated]
	private bool <isInLayoutGroup>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private Vector3 <localPosition>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	private UIBehaviourHandler <uiBehaviourHandler>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private bool <updateStartPositionInLateUpdate>k__BackingField; //Field offset: 0x80

	protected virtual UnityAction addResetToOffStateCallback
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction addResetToOnStateCallback
	{
		 get { } //Length: 113
	}

	public bool anyAnimationIsActive
	{
		 get { } //Length: 104
	}

	public CanvasGroup canvasGroup
	{
		 get { } //Length: 340
	}

	protected virtual UnityAction instantPlayOffAnimation
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction instantPlayOnAnimation
	{
		 get { } //Length: 113
	}

	private bool isInLayoutGroup
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private Vector3 localPosition
	{
		[CompilerGenerated]
		private get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public UIAnimation offAnimation
	{
		 get { } //Length: 212
	}

	protected virtual bool offAnimationIsActive
	{
		 get { } //Length: 48
	}

	public UIAnimation onAnimation
	{
		 get { } //Length: 212
	}

	protected virtual bool onAnimationIsActive
	{
		 get { } //Length: 48
	}

	protected virtual UnityAction playOffAnimation
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction playOnAnimation
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction removeResetToOffStateCallback
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction removeResetToOnStateCallback
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction reverseOffAnimation
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction reverseOnAnimation
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction stopOffAnimation
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction stopOnAnimation
	{
		 get { } //Length: 113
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
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public UIToggleUIAnimator() { }

	[CompilerGenerated]
	private void <get_addResetToOffStateCallback>b__52_0() { }

	[CompilerGenerated]
	private void <get_addResetToOnStateCallback>b__48_0() { }

	[CompilerGenerated]
	private void <get_instantPlayOffAnimation>b__42_0() { }

	[CompilerGenerated]
	private void <get_instantPlayOnAnimation>b__40_0() { }

	[CompilerGenerated]
	private void <get_playOffAnimation>b__34_0() { }

	[CompilerGenerated]
	private void <get_playOnAnimation>b__32_0() { }

	[CompilerGenerated]
	private void <get_removeResetToOffStateCallback>b__54_0() { }

	[CompilerGenerated]
	private void <get_removeResetToOnStateCallback>b__50_0() { }

	[CompilerGenerated]
	private void <get_reverseOffAnimation>b__38_0() { }

	[CompilerGenerated]
	private void <get_reverseOnAnimation>b__36_0() { }

	[CompilerGenerated]
	private void <get_stopOffAnimation>b__46_0() { }

	[CompilerGenerated]
	private void <get_stopOnAnimation>b__44_0() { }

	protected virtual void Awake() { }

	protected virtual UnityAction get_addResetToOffStateCallback() { }

	protected virtual UnityAction get_addResetToOnStateCallback() { }

	public bool get_anyAnimationIsActive() { }

	public CanvasGroup get_canvasGroup() { }

	protected virtual UnityAction get_instantPlayOffAnimation() { }

	protected virtual UnityAction get_instantPlayOnAnimation() { }

	[CompilerGenerated]
	private bool get_isInLayoutGroup() { }

	[CompilerGenerated]
	private Vector3 get_localPosition() { }

	public UIAnimation get_offAnimation() { }

	protected virtual bool get_offAnimationIsActive() { }

	public UIAnimation get_onAnimation() { }

	protected virtual bool get_onAnimationIsActive() { }

	protected virtual UnityAction get_playOffAnimation() { }

	protected virtual UnityAction get_playOnAnimation() { }

	protected virtual UnityAction get_removeResetToOffStateCallback() { }

	protected virtual UnityAction get_removeResetToOnStateCallback() { }

	protected virtual UnityAction get_reverseOffAnimation() { }

	protected virtual UnityAction get_reverseOnAnimation() { }

	protected virtual UnityAction get_stopOffAnimation() { }

	protected virtual UnityAction get_stopOnAnimation() { }

	[CompilerGenerated]
	private UIBehaviourHandler get_uiBehaviourHandler() { }

	[CompilerGenerated]
	private bool get_updateStartPositionInLateUpdate() { }

	private void LateUpdate() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	private void RefreshLayout() { }

	private void RefreshStartPosition() { }

	private static void ResetAnimation(UIAnimation target) { }

	public virtual void ResetToStartValues(bool forced = false) { }

	[CompilerGenerated]
	private void set_isInLayoutGroup(bool value) { }

	[CompilerGenerated]
	private void set_localPosition(Vector3 value) { }

	[CompilerGenerated]
	private void set_uiBehaviourHandler(UIBehaviourHandler value) { }

	[CompilerGenerated]
	private void set_updateStartPositionInLateUpdate(bool value) { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	public void SetStartAlpha(float value) { }

	public void SetStartPosition(Vector3 value) { }

	public void SetStartRotation(Vector3 value) { }

	public void SetStartScale(Vector3 value) { }

	public virtual void StopAllReactions() { }

	private void UpdateLayout() { }

	public virtual void UpdateSettings() { }

	public void UpdateStartPosition() { }

}

