namespace Doozy.Runtime.UIManager.Animators;

[AddComponentMenu("UI/Containers/Animators/UIContainer Float Animator")]
public class UIContainerFloatAnimator : BaseUIContainerAnimator
{
	public ReflectedFloat ValueTarget; //Field offset: 0x58
	[SerializeField]
	private FloatAnimation ShowAnimation; //Field offset: 0x60
	[SerializeField]
	private FloatAnimation HideAnimation; //Field offset: 0x68

	public FloatAnimation hideAnimation
	{
		 get { } //Length: 263
	}

	public bool isValid
	{
		 get { } //Length: 42
	}

	public FloatAnimation showAnimation
	{
		 get { } //Length: 263
	}

	public UIContainerFloatAnimator() { }

	protected virtual void Awake() { }

	protected virtual void ConnectToController() { }

	protected virtual void DisconnectFromController() { }

	public FloatAnimation get_hideAnimation() { }

	public bool get_isValid() { }

	public FloatAnimation get_showAnimation() { }

	public virtual void Hide() { }

	public virtual void InstantHide() { }

	public virtual void InstantShow() { }

	protected virtual void OnDestroy() { }

	private void OnReverseHideComplete() { }

	private void OnReverseShowComplete() { }

	private static void ResetAnimation(FloatAnimation animation) { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual void ReverseHide() { }

	public virtual void ReverseShow() { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	private void SetTarget(object reflectedValue) { }

	private void SetTarget(ReflectedFloat reflectedValue) { }

	public virtual void Show() { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

