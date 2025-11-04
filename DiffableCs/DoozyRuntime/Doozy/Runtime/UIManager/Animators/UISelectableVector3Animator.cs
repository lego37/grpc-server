namespace Doozy.Runtime.UIManager.Animators;

[AddComponentMenu("UI/Components/Animators/UISelectable Vector3 Animator")]
public class UISelectableVector3Animator : BaseUISelectableAnimator
{
	public ReflectedVector3 ValueTarget; //Field offset: 0x50
	[SerializeField]
	private Vector3Animation NormalAnimation; //Field offset: 0x58
	[SerializeField]
	private Vector3Animation HighlightedAnimation; //Field offset: 0x60
	[SerializeField]
	private Vector3Animation PressedAnimation; //Field offset: 0x68
	[SerializeField]
	private Vector3Animation SelectedAnimation; //Field offset: 0x70
	[SerializeField]
	private Vector3Animation DisabledAnimation; //Field offset: 0x78

	public bool anyAnimationIsActive
	{
		 get { } //Length: 242
	}

	public Vector3Animation disabledAnimation
	{
		 get { } //Length: 263
	}

	public Vector3Animation highlightedAnimation
	{
		 get { } //Length: 263
	}

	public bool isValid
	{
		 get { } //Length: 42
	}

	public Vector3Animation normalAnimation
	{
		 get { } //Length: 263
	}

	public Vector3Animation pressedAnimation
	{
		 get { } //Length: 263
	}

	public Vector3Animation selectedAnimation
	{
		 get { } //Length: 263
	}

	public UISelectableVector3Animator() { }

	protected virtual void Awake() { }

	public bool get_anyAnimationIsActive() { }

	public Vector3Animation get_disabledAnimation() { }

	public Vector3Animation get_highlightedAnimation() { }

	public bool get_isValid() { }

	public Vector3Animation get_normalAnimation() { }

	public Vector3Animation get_pressedAnimation() { }

	public Vector3Animation get_selectedAnimation() { }

	public Vector3Animation GetAnimation(UISelectionState state) { }

	public virtual bool IsStateEnabled(UISelectionState state) { }

	protected virtual void OnDestroy() { }

	public virtual void Play(UISelectionState state) { }

	private void ResetAnimation(UISelectionState state) { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

