namespace Doozy.Runtime.UIManager.Animators;

[AddComponentMenu("UI/Components/Animators/UIToggle Int Animator")]
public class UIToggleIntAnimator : BaseUIToggleAnimator
{
	public ReflectedInt ValueTarget; //Field offset: 0x50
	[SerializeField]
	private IntAnimation OnAnimation; //Field offset: 0x58
	[SerializeField]
	private IntAnimation OffAnimation; //Field offset: 0x60

	protected virtual UnityAction addResetToOffStateCallback
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction addResetToOnStateCallback
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction instantPlayOffAnimation
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction instantPlayOnAnimation
	{
		 get { } //Length: 113
	}

	public bool isValid
	{
		 get { } //Length: 42
	}

	public IntAnimation offAnimation
	{
		 get { } //Length: 263
	}

	protected virtual bool offAnimationIsActive
	{
		 get { } //Length: 48
	}

	public IntAnimation onAnimation
	{
		 get { } //Length: 263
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

	public UIToggleIntAnimator() { }

	[CompilerGenerated]
	private void <get_addResetToOffStateCallback>b__34_0() { }

	[CompilerGenerated]
	private void <get_addResetToOnStateCallback>b__30_0() { }

	[CompilerGenerated]
	private void <get_instantPlayOffAnimation>b__24_0() { }

	[CompilerGenerated]
	private void <get_instantPlayOnAnimation>b__22_0() { }

	[CompilerGenerated]
	private void <get_playOffAnimation>b__16_0() { }

	[CompilerGenerated]
	private void <get_playOnAnimation>b__14_0() { }

	[CompilerGenerated]
	private void <get_removeResetToOffStateCallback>b__36_0() { }

	[CompilerGenerated]
	private void <get_removeResetToOnStateCallback>b__32_0() { }

	[CompilerGenerated]
	private void <get_reverseOffAnimation>b__20_0() { }

	[CompilerGenerated]
	private void <get_reverseOnAnimation>b__18_0() { }

	[CompilerGenerated]
	private void <get_stopOffAnimation>b__28_0() { }

	[CompilerGenerated]
	private void <get_stopOnAnimation>b__26_0() { }

	protected virtual void Awake() { }

	protected virtual UnityAction get_addResetToOffStateCallback() { }

	protected virtual UnityAction get_addResetToOnStateCallback() { }

	protected virtual UnityAction get_instantPlayOffAnimation() { }

	protected virtual UnityAction get_instantPlayOnAnimation() { }

	public bool get_isValid() { }

	public IntAnimation get_offAnimation() { }

	protected virtual bool get_offAnimationIsActive() { }

	public IntAnimation get_onAnimation() { }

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

	private static void ResetAnimation(IntAnimation animation) { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	private void SetTarget(ReflectedInt reflectedValue) { }

	private void SetTarget(object reflectedValue) { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

