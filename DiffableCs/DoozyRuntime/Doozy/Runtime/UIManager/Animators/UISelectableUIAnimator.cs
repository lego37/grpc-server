namespace Doozy.Runtime.UIManager.Animators;

[AddComponentMenu("UI/Components/Animators/UISelectable UIAnimator")]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasGroup))]
public class UISelectableUIAnimator : BaseUISelectableAnimator
{
	private CanvasGroup m_CanvasGroup; //Field offset: 0x50
	[SerializeField]
	private UIAnimation NormalAnimation; //Field offset: 0x58
	[SerializeField]
	private UIAnimation HighlightedAnimation; //Field offset: 0x60
	[SerializeField]
	private UIAnimation PressedAnimation; //Field offset: 0x68
	[SerializeField]
	private UIAnimation SelectedAnimation; //Field offset: 0x70
	[SerializeField]
	private UIAnimation DisabledAnimation; //Field offset: 0x78
	[CompilerGenerated]
	private bool <isInLayoutGroup>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private Vector3 <localPosition>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	private UIBehaviourHandler <uiBehaviourHandler>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private bool <updateStartPositionInLateUpdate>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private bool <playStateAnimationFromLateUpdate>k__BackingField; //Field offset: 0x99

	public bool anyAnimationIsActive
	{
		 get { } //Length: 242
	}

	public CanvasGroup canvasGroup
	{
		 get { } //Length: 340
	}

	public UIAnimation disabledAnimation
	{
		 get { } //Length: 212
	}

	public UIAnimation highlightedAnimation
	{
		 get { } //Length: 212
	}

	private bool isInLayoutGroup
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private Vector3 localPosition
	{
		[CompilerGenerated]
		private get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	public UIAnimation normalAnimation
	{
		 get { } //Length: 212
	}

	private bool playStateAnimationFromLateUpdate
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public UIAnimation pressedAnimation
	{
		 get { } //Length: 212
	}

	public UIAnimation selectedAnimation
	{
		 get { } //Length: 212
	}

	private UIBehaviourHandler uiBehaviourHandler
	{
		[CompilerGenerated]
		private get { } //Length: 8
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

	public UISelectableUIAnimator() { }

	protected virtual void Awake() { }

	public bool get_anyAnimationIsActive() { }

	public CanvasGroup get_canvasGroup() { }

	public UIAnimation get_disabledAnimation() { }

	public UIAnimation get_highlightedAnimation() { }

	[CompilerGenerated]
	private bool get_isInLayoutGroup() { }

	[CompilerGenerated]
	private Vector3 get_localPosition() { }

	public UIAnimation get_normalAnimation() { }

	[CompilerGenerated]
	private bool get_playStateAnimationFromLateUpdate() { }

	public UIAnimation get_pressedAnimation() { }

	public UIAnimation get_selectedAnimation() { }

	[CompilerGenerated]
	private UIBehaviourHandler get_uiBehaviourHandler() { }

	[CompilerGenerated]
	private bool get_updateStartPositionInLateUpdate() { }

	public UIAnimation GetAnimation(UISelectionState state) { }

	public virtual bool IsStateEnabled(UISelectionState state) { }

	private void LateUpdate() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	private void OnRectTransformDimensionsChange() { }

	public virtual void Play(UISelectionState state) { }

	private void RefreshLayout() { }

	private static void ResetAnimation(UIAnimation target) { }

	public virtual void ResetToStartValues(bool forced = false) { }

	[CompilerGenerated]
	private void set_isInLayoutGroup(bool value) { }

	[CompilerGenerated]
	private void set_localPosition(Vector3 value) { }

	[CompilerGenerated]
	private void set_playStateAnimationFromLateUpdate(bool value) { }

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

