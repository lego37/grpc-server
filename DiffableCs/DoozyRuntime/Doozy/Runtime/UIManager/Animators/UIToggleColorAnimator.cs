namespace Doozy.Runtime.UIManager.Animators;

[AddComponentMenu("UI/Components/Animators/UIToggle Color Animator")]
public class UIToggleColorAnimator : BaseUIToggleAnimator
{
	[SerializeField]
	private ReactorColorTarget ColorTarget; //Field offset: 0x50
	[SerializeField]
	private ColorAnimation OnAnimation; //Field offset: 0x58
	[SerializeField]
	private ColorAnimation OffAnimation; //Field offset: 0x60

	protected virtual UnityAction addResetToOffStateCallback
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction addResetToOnStateCallback
	{
		 get { } //Length: 113
	}

	public ReactorColorTarget colorTarget
	{
		 get { } //Length: 5
	}

	public bool hasColorTarget
	{
		 get { } //Length: 202
	}

	protected virtual UnityAction instantPlayOffAnimation
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction instantPlayOnAnimation
	{
		 get { } //Length: 113
	}

	public ColorAnimation offAnimation
	{
		 get { } //Length: 180
	}

	protected virtual bool offAnimationIsActive
	{
		 get { } //Length: 48
	}

	public ColorAnimation onAnimation
	{
		 get { } //Length: 180
	}

	protected virtual bool onAnimationIsActive
	{
		 get { } //Length: 48
	}

	protected virtual UnityAction playOffAnimation
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction playOnAnimation
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction removeResetToOffStateCallback
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction removeResetToOnStateCallback
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction reverseOffAnimation
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction reverseOnAnimation
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction stopOffAnimation
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction stopOnAnimation
	{
		 get { } //Length: 113
	}

	public UIToggleColorAnimator() { }

	[CompilerGenerated]
	private void <get_addResetToOffStateCallback>b__36_0() { }

	[CompilerGenerated]
	private void <get_addResetToOnStateCallback>b__32_0() { }

	[CompilerGenerated]
	private void <get_instantPlayOffAnimation>b__26_0() { }

	[CompilerGenerated]
	private void <get_instantPlayOnAnimation>b__24_0() { }

	[CompilerGenerated]
	private void <get_playOffAnimation>b__18_0() { }

	[CompilerGenerated]
	private void <get_playOnAnimation>b__16_0() { }

	[CompilerGenerated]
	private void <get_removeResetToOffStateCallback>b__38_0() { }

	[CompilerGenerated]
	private void <get_removeResetToOnStateCallback>b__34_0() { }

	[CompilerGenerated]
	private void <get_reverseOffAnimation>b__22_0() { }

	[CompilerGenerated]
	private void <get_reverseOnAnimation>b__20_0() { }

	[CompilerGenerated]
	private void <get_stopOffAnimation>b__30_0() { }

	[CompilerGenerated]
	private void <get_stopOnAnimation>b__28_0() { }

	protected virtual void Awake() { }

	public void FindTarget() { }

	protected virtual UnityAction get_addResetToOffStateCallback() { }

	protected virtual UnityAction get_addResetToOnStateCallback() { }

	public ReactorColorTarget get_colorTarget() { }

	public bool get_hasColorTarget() { }

	protected virtual UnityAction get_instantPlayOffAnimation() { }

	protected virtual UnityAction get_instantPlayOnAnimation() { }

	public ColorAnimation get_offAnimation() { }

	protected virtual bool get_offAnimationIsActive() { }

	public ColorAnimation get_onAnimation() { }

	protected virtual bool get_onAnimationIsActive() { }

	protected virtual UnityAction get_playOffAnimation() { }

	protected virtual UnityAction get_playOnAnimation() { }

	protected virtual UnityAction get_removeResetToOffStateCallback() { }

	protected virtual UnityAction get_removeResetToOnStateCallback() { }

	protected virtual UnityAction get_reverseOffAnimation() { }

	protected virtual UnityAction get_reverseOnAnimation() { }

	protected virtual UnityAction get_stopOffAnimation() { }

	protected virtual UnityAction get_stopOnAnimation() { }

	protected virtual void OnDestroy() { }

	private static void ResetAnimation(ColorAnimation target) { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	public void SetStartColor(Color color) { }

	public void SetStartColorForOff(Color color) { }

	public void SetStartColorForOn(Color color) { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

