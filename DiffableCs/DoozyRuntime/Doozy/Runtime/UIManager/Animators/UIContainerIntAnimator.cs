namespace Doozy.Runtime.UIManager.Animators;

[AddComponentMenu("UI/Containers/Animators/UIContainer Int Animator")]
public class UIContainerIntAnimator : BaseUIContainerAnimator
{
	public ReflectedInt ValueTarget; //Field offset: 0x58
	[SerializeField]
	private IntAnimation ShowAnimation; //Field offset: 0x60
	[SerializeField]
	private IntAnimation HideAnimation; //Field offset: 0x68

	public IntAnimation hideAnimation
	{
		 get { } //Length: 263
	}

	public bool isValid
	{
		 get { } //Length: 42
	}

	public IntAnimation showAnimation
	{
		 get { } //Length: 263
	}

	public UIContainerIntAnimator() { }

	protected virtual void Awake() { }

	protected virtual void ConnectToController() { }

	protected virtual void DisconnectFromController() { }

	public IntAnimation get_hideAnimation() { }

	public bool get_isValid() { }

	public IntAnimation get_showAnimation() { }

	public virtual void Hide() { }

	public virtual void InstantHide() { }

	public virtual void InstantShow() { }

	protected virtual void OnDestroy() { }

	private void OnReverseHideComplete() { }

	private void OnReverseShowComplete() { }

	private static void ResetAnimation(IntAnimation animation) { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual void ReverseHide() { }

	public virtual void ReverseShow() { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	private void SetTarget(object reflectedValue) { }

	private void SetTarget(ReflectedInt reflectedValue) { }

	public virtual void Show() { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

