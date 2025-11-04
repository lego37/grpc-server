namespace Doozy.Runtime.UIManager.Animators;

[AddComponentMenu("UI/Components/Animators/UISelectable Vector2 Animator")]
public class UISelectableVector2Animator : BaseUISelectableAnimator
{
	public ReflectedVector2 ValueTarget; //Field offset: 0x50
	[SerializeField]
	private Vector2Animation NormalAnimation; //Field offset: 0x58
	[SerializeField]
	private Vector2Animation HighlightedAnimation; //Field offset: 0x60
	[SerializeField]
	private Vector2Animation PressedAnimation; //Field offset: 0x68
	[SerializeField]
	private Vector2Animation SelectedAnimation; //Field offset: 0x70
	[SerializeField]
	private Vector2Animation DisabledAnimation; //Field offset: 0x78

	public bool anyAnimationIsActive
	{
		 get { } //Length: 242
	}

	public Vector2Animation disabledAnimation
	{
		 get { } //Length: 263
	}

	public Vector2Animation highlightedAnimation
	{
		 get { } //Length: 263
	}

	public bool isValid
	{
		 get { } //Length: 42
	}

	public Vector2Animation normalAnimation
	{
		 get { } //Length: 263
	}

	public Vector2Animation pressedAnimation
	{
		 get { } //Length: 263
	}

	public Vector2Animation selectedAnimation
	{
		 get { } //Length: 263
	}

	public UISelectableVector2Animator() { }

	protected virtual void Awake() { }

	public bool get_anyAnimationIsActive() { }

	public Vector2Animation get_disabledAnimation() { }

	public Vector2Animation get_highlightedAnimation() { }

	public bool get_isValid() { }

	public Vector2Animation get_normalAnimation() { }

	public Vector2Animation get_pressedAnimation() { }

	public Vector2Animation get_selectedAnimation() { }

	public Vector2Animation GetAnimation(UISelectionState state) { }

	public virtual bool IsStateEnabled(UISelectionState state) { }

	protected virtual void OnDestroy() { }

	public virtual void Play(UISelectionState state) { }

	private void ResetAnimation(UISelectionState state) { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

