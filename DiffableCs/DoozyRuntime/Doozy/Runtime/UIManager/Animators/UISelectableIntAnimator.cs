namespace Doozy.Runtime.UIManager.Animators;

[AddComponentMenu("UI/Components/Animators/UISelectable Int Animator")]
public class UISelectableIntAnimator : BaseUISelectableAnimator
{
	public ReflectedInt ValueTarget; //Field offset: 0x50
	[SerializeField]
	private IntAnimation NormalAnimation; //Field offset: 0x58
	[SerializeField]
	private IntAnimation HighlightedAnimation; //Field offset: 0x60
	[SerializeField]
	private IntAnimation PressedAnimation; //Field offset: 0x68
	[SerializeField]
	private IntAnimation SelectedAnimation; //Field offset: 0x70
	[SerializeField]
	private IntAnimation DisabledAnimation; //Field offset: 0x78

	public bool anyAnimationIsActive
	{
		 get { } //Length: 242
	}

	public IntAnimation disabledAnimation
	{
		 get { } //Length: 263
	}

	public IntAnimation highlightedAnimation
	{
		 get { } //Length: 263
	}

	public bool isValid
	{
		 get { } //Length: 42
	}

	public IntAnimation normalAnimation
	{
		 get { } //Length: 263
	}

	public IntAnimation pressedAnimation
	{
		 get { } //Length: 263
	}

	public IntAnimation selectedAnimation
	{
		 get { } //Length: 263
	}

	public UISelectableIntAnimator() { }

	protected virtual void Awake() { }

	public bool get_anyAnimationIsActive() { }

	public IntAnimation get_disabledAnimation() { }

	public IntAnimation get_highlightedAnimation() { }

	public bool get_isValid() { }

	public IntAnimation get_normalAnimation() { }

	public IntAnimation get_pressedAnimation() { }

	public IntAnimation get_selectedAnimation() { }

	public IntAnimation GetAnimation(UISelectionState state) { }

	public virtual bool IsStateEnabled(UISelectionState state) { }

	protected virtual void OnDestroy() { }

	public virtual void Play(UISelectionState state) { }

	private void ResetAnimation(UISelectionState state) { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

