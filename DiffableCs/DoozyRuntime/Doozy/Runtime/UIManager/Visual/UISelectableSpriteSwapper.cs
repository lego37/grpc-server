namespace Doozy.Runtime.UIManager.Visual;

[AddComponentMenu("UI/Components/Addons/UISelectable SpriteSwapper")]
public class UISelectableSpriteSwapper : BaseUISelectableAnimator
{
	[SerializeField]
	private ReactorSpriteTarget SpriteTarget; //Field offset: 0x50
	[SerializeField]
	private Sprite NormalSprite; //Field offset: 0x58
	[SerializeField]
	private Sprite HighlightedSprite; //Field offset: 0x60
	[SerializeField]
	private Sprite PressedSprite; //Field offset: 0x68
	[SerializeField]
	private Sprite SelectedSprite; //Field offset: 0x70
	[SerializeField]
	private Sprite DisabledSprite; //Field offset: 0x78

	public Sprite disabledSprite
	{
		 get { } //Length: 5
	}

	public bool hasSpriteTarget
	{
		 get { } //Length: 202
	}

	public Sprite highlightedSprite
	{
		 get { } //Length: 5
	}

	public Sprite normalSprite
	{
		 get { } //Length: 5
	}

	public Sprite pressedSprite
	{
		 get { } //Length: 5
	}

	public Sprite selectedSprite
	{
		 get { } //Length: 5
	}

	public ReactorSpriteTarget spriteTarget
	{
		 get { } //Length: 5
	}

	public UISelectableSpriteSwapper() { }

	protected virtual void Awake() { }

	public void FindTarget() { }

	public Sprite get_disabledSprite() { }

	public bool get_hasSpriteTarget() { }

	public Sprite get_highlightedSprite() { }

	public Sprite get_normalSprite() { }

	public Sprite get_pressedSprite() { }

	public Sprite get_selectedSprite() { }

	public ReactorSpriteTarget get_spriteTarget() { }

	public virtual bool IsStateEnabled(UISelectionState state) { }

	public virtual void Play(UISelectionState state) { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

