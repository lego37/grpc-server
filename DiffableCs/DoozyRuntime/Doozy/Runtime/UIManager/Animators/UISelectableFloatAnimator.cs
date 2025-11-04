namespace Doozy.Runtime.UIManager.Animators;

[AddComponentMenu("UI/Components/Animators/UISelectable Float Animator")]
public class UISelectableFloatAnimator : BaseUISelectableAnimator
{
	public ReflectedFloat ValueTarget; //Field offset: 0x50
	[SerializeField]
	private FloatAnimation NormalAnimation; //Field offset: 0x58
	[SerializeField]
	private FloatAnimation HighlightedAnimation; //Field offset: 0x60
	[SerializeField]
	private FloatAnimation PressedAnimation; //Field offset: 0x68
	[SerializeField]
	private FloatAnimation SelectedAnimation; //Field offset: 0x70
	[SerializeField]
	private FloatAnimation DisabledAnimation; //Field offset: 0x78

	public bool anyAnimationIsActive
	{
		 get { } //Length: 242
	}

	public FloatAnimation disabledAnimation
	{
		 get { } //Length: 263
	}

	public FloatAnimation highlightedAnimation
	{
		 get { } //Length: 263
	}

	public bool isValid
	{
		 get { } //Length: 42
	}

	public FloatAnimation normalAnimation
	{
		 get { } //Length: 263
	}

	public FloatAnimation pressedAnimation
	{
		 get { } //Length: 263
	}

	public FloatAnimation selectedAnimation
	{
		 get { } //Length: 263
	}

	public UISelectableFloatAnimator() { }

	protected virtual void Awake() { }

	public bool get_anyAnimationIsActive() { }

	public FloatAnimation get_disabledAnimation() { }

	public FloatAnimation get_highlightedAnimation() { }

	public bool get_isValid() { }

	public FloatAnimation get_normalAnimation() { }

	public FloatAnimation get_pressedAnimation() { }

	public FloatAnimation get_selectedAnimation() { }

	public FloatAnimation GetAnimation(UISelectionState state) { }

	public virtual bool IsStateEnabled(UISelectionState state) { }

	protected virtual void OnDestroy() { }

	public virtual void Play(UISelectionState state) { }

	private void ResetAnimation(UISelectionState state) { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

