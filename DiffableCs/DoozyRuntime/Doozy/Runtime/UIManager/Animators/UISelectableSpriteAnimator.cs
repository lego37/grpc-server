namespace Doozy.Runtime.UIManager.Animators;

[AddComponentMenu("UI/Components/Animators/UISelectable Sprite Animator")]
public class UISelectableSpriteAnimator : BaseUISelectableAnimator
{
	[SerializeField]
	private ReactorSpriteTarget SpriteTarget; //Field offset: 0x50
	[SerializeField]
	private SpriteAnimation NormalAnimation; //Field offset: 0x58
	[SerializeField]
	private SpriteAnimation HighlightedAnimation; //Field offset: 0x60
	[SerializeField]
	private SpriteAnimation PressedAnimation; //Field offset: 0x68
	[SerializeField]
	private SpriteAnimation SelectedAnimation; //Field offset: 0x70
	[SerializeField]
	private SpriteAnimation DisabledAnimation; //Field offset: 0x78

	public SpriteAnimation disabledAnimation
	{
		 get { } //Length: 180
	}

	public bool hasSpriteTarget
	{
		 get { } //Length: 202
	}

	public SpriteAnimation highlightedAnimation
	{
		 get { } //Length: 180
	}

	public SpriteAnimation normalAnimation
	{
		 get { } //Length: 180
	}

	public SpriteAnimation pressedAnimation
	{
		 get { } //Length: 180
	}

	public SpriteAnimation selectedAnimation
	{
		 get { } //Length: 180
	}

	public ReactorSpriteTarget spriteTarget
	{
		 get { } //Length: 5
	}

	public UISelectableSpriteAnimator() { }

	protected virtual void Awake() { }

	public void FindTarget() { }

	public SpriteAnimation get_disabledAnimation() { }

	public bool get_hasSpriteTarget() { }

	public SpriteAnimation get_highlightedAnimation() { }

	public SpriteAnimation get_normalAnimation() { }

	public SpriteAnimation get_pressedAnimation() { }

	public SpriteAnimation get_selectedAnimation() { }

	public ReactorSpriteTarget get_spriteTarget() { }

	public SpriteAnimation GetAnimation(UISelectionState state) { }

	public virtual bool IsStateEnabled(UISelectionState state) { }

	protected virtual void OnDestroy() { }

	public virtual void Play(UISelectionState state) { }

	private void ResetAnimation(UISelectionState state) { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

