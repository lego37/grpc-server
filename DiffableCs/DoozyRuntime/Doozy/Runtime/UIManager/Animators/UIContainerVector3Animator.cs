namespace Doozy.Runtime.UIManager.Animators;

[AddComponentMenu("UI/Containers/Animators/UIContainer Vector3 Animator")]
public class UIContainerVector3Animator : BaseUIContainerAnimator
{
	public ReflectedVector3 ValueTarget; //Field offset: 0x58
	[SerializeField]
	private Vector3Animation ShowAnimation; //Field offset: 0x60
	[SerializeField]
	private Vector3Animation HideAnimation; //Field offset: 0x68

	public Vector3Animation hideAnimation
	{
		 get { } //Length: 263
	}

	public bool isValid
	{
		 get { } //Length: 42
	}

	public Vector3Animation showAnimation
	{
		 get { } //Length: 263
	}

	public UIContainerVector3Animator() { }

	protected virtual void Awake() { }

	protected virtual void ConnectToController() { }

	protected virtual void DisconnectFromController() { }

	public Vector3Animation get_hideAnimation() { }

	public bool get_isValid() { }

	public Vector3Animation get_showAnimation() { }

	public virtual void Hide() { }

	public virtual void InstantHide() { }

	public virtual void InstantShow() { }

	protected virtual void OnDestroy() { }

	private void OnReverseHideComplete() { }

	private void OnReverseShowComplete() { }

	private static void ResetAnimation(Vector3Animation animation) { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual void ReverseHide() { }

	public virtual void ReverseShow() { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	private void SetTarget(object reflectedValue) { }

	private void SetTarget(ReflectedVector3 reflectedValue) { }

	public virtual void Show() { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

