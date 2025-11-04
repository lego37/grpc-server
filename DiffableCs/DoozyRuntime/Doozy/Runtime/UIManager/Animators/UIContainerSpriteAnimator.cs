namespace Doozy.Runtime.UIManager.Animators;

[AddComponentMenu("UI/Containers/Animators/UIContainer Sprite Animator")]
public class UIContainerSpriteAnimator : BaseUIContainerAnimator
{
	[SerializeField]
	private ReactorSpriteTarget SpriteTarget; //Field offset: 0x58
	[SerializeField]
	private SpriteAnimation ShowAnimation; //Field offset: 0x60
	[SerializeField]
	private SpriteAnimation HideAnimation; //Field offset: 0x68

	public bool hasSpriteTarget
	{
		 get { } //Length: 202
	}

	public SpriteAnimation hideAnimation
	{
		 get { } //Length: 180
	}

	public SpriteAnimation showAnimation
	{
		 get { } //Length: 180
	}

	public ReactorSpriteTarget spriteTarget
	{
		 get { } //Length: 5
	}

	public UIContainerSpriteAnimator() { }

	protected virtual void Awake() { }

	protected virtual void ConnectToController() { }

	protected virtual void DisconnectFromController() { }

	public void FindTarget() { }

	public bool get_hasSpriteTarget() { }

	public SpriteAnimation get_hideAnimation() { }

	public SpriteAnimation get_showAnimation() { }

	public ReactorSpriteTarget get_spriteTarget() { }

	public virtual void Hide() { }

	public virtual void InstantHide() { }

	public virtual void InstantShow() { }

	protected virtual void OnDestroy() { }

	private void OnReverseHideComplete() { }

	private void OnReverseShowComplete() { }

	private static void ResetAnimation(SpriteAnimation target) { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual void ReverseHide() { }

	public virtual void ReverseShow() { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	public virtual void Show() { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

