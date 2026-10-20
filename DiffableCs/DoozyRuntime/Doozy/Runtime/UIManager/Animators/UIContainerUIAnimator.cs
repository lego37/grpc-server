namespace Doozy.Runtime.UIManager.Animators;

[AddComponentMenu("UI/Containers/Animators/UIContainer UIAnimator")]
[RequireComponent(typeof(CanvasGroup))]
[RequireComponent(typeof(RectTransform))]
public class UIContainerUIAnimator : BaseUIContainerAnimator
{
	private CanvasGroup m_CanvasGroup; //Field offset: 0x58
	[SerializeField]
	private UIAnimation ShowAnimation; //Field offset: 0x60
	[SerializeField]
	private UIAnimation HideAnimation; //Field offset: 0x68
	[CompilerGenerated]
	private bool <isInLayoutGroup>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private Vector3 <localPosition>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private UIBehaviourHandler <uiBehaviourHandler>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private bool <updateStartPositionInLateUpdate>k__BackingField; //Field offset: 0x88

	public bool anyAnimationIsActive
	{
		 get { } //Length: 104
	}

	public CanvasGroup canvasGroup
	{
		 get { } //Length: 340
	}

	public UIAnimation hideAnimation
	{
		 get { } //Length: 212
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

	public UIAnimation showAnimation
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

	public UIContainerUIAnimator() { }

	protected virtual void Awake() { }

	protected virtual void ConnectToController() { }

	protected virtual void DisconnectFromController() { }

	public bool get_anyAnimationIsActive() { }

	public CanvasGroup get_canvasGroup() { }

	public UIAnimation get_hideAnimation() { }

	[CompilerGenerated]
	private bool get_isInLayoutGroup() { }

	[CompilerGenerated]
	private Vector3 get_localPosition() { }

	public UIAnimation get_showAnimation() { }

	[CompilerGenerated]
	private UIBehaviourHandler get_uiBehaviourHandler() { }

	[CompilerGenerated]
	private bool get_updateStartPositionInLateUpdate() { }

	public virtual void Hide() { }

	public virtual void InstantHide() { }

	public virtual void InstantShow() { }

	private void LateUpdate() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	private void OnReverseHideComplete() { }

	private void OnReverseShowComplete() { }

	private void RefreshLayout() { }

	private void RefreshStartPosition() { }

	private static void ResetAnimation(UIAnimation target) { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual void ReverseHide() { }

	public virtual void ReverseShow() { }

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

	public virtual void Show() { }

	public virtual void StopAllReactions() { }

	private void UpdateLayout() { }

	public virtual void UpdateSettings() { }

	public void UpdateStartPosition() { }

}

