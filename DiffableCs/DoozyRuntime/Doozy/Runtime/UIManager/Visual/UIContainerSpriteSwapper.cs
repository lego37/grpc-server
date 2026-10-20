namespace Doozy.Runtime.UIManager.Visual;

[AddComponentMenu("UI/Containers/Addons/UIContainer SpriteSwapper")]
public class UIContainerSpriteSwapper : BaseUIContainerAnimator
{
	[SerializeField]
	private ReactorSpriteTarget SpriteTarget; //Field offset: 0x58
	[SerializeField]
	private Sprite ShowSprite; //Field offset: 0x60
	[SerializeField]
	private Sprite HideSprite; //Field offset: 0x68

	public bool hasSpriteTarget
	{
		 get { } //Length: 202
	}

	public Sprite hideSprite
	{
		 get { } //Length: 5
	}

	public Sprite showSprite
	{
		 get { } //Length: 5
	}

	public ReactorSpriteTarget spriteTarget
	{
		 get { } //Length: 5
	}

	public UIContainerSpriteSwapper() { }

	protected virtual void Awake() { }

	public void FindTarget() { }

	public bool get_hasSpriteTarget() { }

	public Sprite get_hideSprite() { }

	public Sprite get_showSprite() { }

	public ReactorSpriteTarget get_spriteTarget() { }

	public virtual void Hide() { }

	public virtual void InstantHide() { }

	public virtual void InstantShow() { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual void ReverseHide() { }

	public virtual void ReverseShow() { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	public virtual void Show() { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

