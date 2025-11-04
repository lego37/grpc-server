namespace Doozy.Runtime.UIManager.Animators;

[AddComponentMenu("UI/Components/Animators/UISelectable Color Animator")]
public class UISelectableColorAnimator : BaseUISelectableAnimator
{
	[SerializeField]
	private ReactorColorTarget ColorTarget; //Field offset: 0x50
	[SerializeField]
	private ColorAnimation NormalAnimation; //Field offset: 0x58
	[SerializeField]
	private ColorAnimation HighlightedAnimation; //Field offset: 0x60
	[SerializeField]
	private ColorAnimation PressedAnimation; //Field offset: 0x68
	[SerializeField]
	private ColorAnimation SelectedAnimation; //Field offset: 0x70
	[SerializeField]
	private ColorAnimation DisabledAnimation; //Field offset: 0x78

	public ReactorColorTarget colorTarget
	{
		 get { } //Length: 5
	}

	public ColorAnimation disabledAnimation
	{
		 get { } //Length: 180
	}

	public bool hasColorTarget
	{
		 get { } //Length: 202
	}

	public ColorAnimation highlightedAnimation
	{
		 get { } //Length: 180
	}

	public ColorAnimation normalAnimation
	{
		 get { } //Length: 180
	}

	public ColorAnimation pressedAnimation
	{
		 get { } //Length: 180
	}

	public ColorAnimation selectedAnimation
	{
		 get { } //Length: 180
	}

	public UISelectableColorAnimator() { }

	protected virtual void Awake() { }

	public void FindTarget() { }

	public ReactorColorTarget get_colorTarget() { }

	public ColorAnimation get_disabledAnimation() { }

	public bool get_hasColorTarget() { }

	public ColorAnimation get_highlightedAnimation() { }

	public ColorAnimation get_normalAnimation() { }

	public ColorAnimation get_pressedAnimation() { }

	public ColorAnimation get_selectedAnimation() { }

	public ColorAnimation GetAnimation(UISelectionState state) { }

	public virtual bool IsStateEnabled(UISelectionState state) { }

	protected virtual void OnDestroy() { }

	public virtual void Play(UISelectionState state) { }

	private void ResetAnimation(UISelectionState state) { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	public void SetStartColor(Color color) { }

	public void SetStartColor(Color color, UISelectionState selectionState) { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

