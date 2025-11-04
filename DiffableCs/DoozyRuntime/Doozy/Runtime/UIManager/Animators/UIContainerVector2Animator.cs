namespace Doozy.Runtime.UIManager.Animators;

[AddComponentMenu("UI/Containers/Animators/UIContainer Vector2 Animator")]
public class UIContainerVector2Animator : BaseUIContainerAnimator
{
	public ReflectedVector2 ValueTarget; //Field offset: 0x58
	[SerializeField]
	private Vector2Animation ShowAnimation; //Field offset: 0x60
	[SerializeField]
	private Vector2Animation HideAnimation; //Field offset: 0x68

	public Vector2Animation hideAnimation
	{
		 get { } //Length: 263
	}

	public bool isValid
	{
		 get { } //Length: 42
	}

	public Vector2Animation showAnimation
	{
		 get { } //Length: 263
	}

	public UIContainerVector2Animator() { }

	protected virtual void Awake() { }

	protected virtual void ConnectToController() { }

	protected virtual void DisconnectFromController() { }

	public Vector2Animation get_hideAnimation() { }

	public bool get_isValid() { }

	public Vector2Animation get_showAnimation() { }

	public virtual void Hide() { }

	public virtual void InstantHide() { }

	public virtual void InstantShow() { }

	protected virtual void OnDestroy() { }

	private void OnReverseHideComplete() { }

	private void OnReverseShowComplete() { }

	private static void ResetAnimation(Vector2Animation animation) { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual void ReverseHide() { }

	public virtual void ReverseShow() { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	private void SetTarget(object reflectedValue) { }

	private void SetTarget(ReflectedVector2 reflectedValue) { }

	public virtual void Show() { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

