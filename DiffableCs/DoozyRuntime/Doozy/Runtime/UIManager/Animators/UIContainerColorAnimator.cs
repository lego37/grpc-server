namespace Doozy.Runtime.UIManager.Animators;

[AddComponentMenu("UI/Containers/Animators/UIContainer Color Animator")]
public class UIContainerColorAnimator : BaseUIContainerAnimator
{
	[SerializeField]
	private ReactorColorTarget ColorTarget; //Field offset: 0x58
	[SerializeField]
	private ColorAnimation ShowAnimation; //Field offset: 0x60
	[SerializeField]
	private ColorAnimation HideAnimation; //Field offset: 0x68

	public ReactorColorTarget colorTarget
	{
		 get { } //Length: 5
	}

	public bool hasColorTarget
	{
		 get { } //Length: 202
	}

	public ColorAnimation hideAnimation
	{
		 get { } //Length: 180
	}

	public ColorAnimation showAnimation
	{
		 get { } //Length: 180
	}

	public UIContainerColorAnimator() { }

	protected virtual void Awake() { }

	protected virtual void ConnectToController() { }

	protected virtual void DisconnectFromController() { }

	public void FindTarget() { }

	public ReactorColorTarget get_colorTarget() { }

	public bool get_hasColorTarget() { }

	public ColorAnimation get_hideAnimation() { }

	public ColorAnimation get_showAnimation() { }

	public virtual void Hide() { }

	public virtual void InstantHide() { }

	public virtual void InstantShow() { }

	protected virtual void OnDestroy() { }

	private void OnReverseHideComplete() { }

	private void OnReverseShowComplete() { }

	private static void ResetAnimation(ColorAnimation target) { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual void ReverseHide() { }

	public virtual void ReverseShow() { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	public void SetStartColor(Color color) { }

	public void SetStartColorForHide(Color color) { }

	public void SetStartColorForShow(Color color) { }

	public virtual void Show() { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

