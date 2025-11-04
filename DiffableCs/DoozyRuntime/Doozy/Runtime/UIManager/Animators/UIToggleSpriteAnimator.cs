namespace Doozy.Runtime.UIManager.Animators;

[AddComponentMenu("UI/Components/Animators/UIToggle Sprite Animator")]
public class UIToggleSpriteAnimator : BaseUIToggleAnimator
{
	[SerializeField]
	private ReactorSpriteTarget SpriteTarget; //Field offset: 0x50
	[SerializeField]
	private SpriteAnimation OnAnimation; //Field offset: 0x58
	[SerializeField]
	private SpriteAnimation OffAnimation; //Field offset: 0x60

	protected virtual UnityAction addResetToOffStateCallback
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction addResetToOnStateCallback
	{
		 get { } //Length: 113
	}

	public bool hasSpriteTarget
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

	public SpriteAnimation offAnimation
	{
		 get { } //Length: 180
	}

	protected virtual bool offAnimationIsActive
	{
		 get { } //Length: 48
	}

	public SpriteAnimation onAnimation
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

	public ReactorSpriteTarget spriteTarget
	{
		 get { } //Length: 5
	}

	protected virtual UnityAction stopOffAnimation
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction stopOnAnimation
	{
		 get { } //Length: 113
	}

	public UIToggleSpriteAnimator() { }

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

	public bool get_hasSpriteTarget() { }

	protected virtual UnityAction get_instantPlayOffAnimation() { }

	protected virtual UnityAction get_instantPlayOnAnimation() { }

	public SpriteAnimation get_offAnimation() { }

	protected virtual bool get_offAnimationIsActive() { }

	public SpriteAnimation get_onAnimation() { }

	protected virtual bool get_onAnimationIsActive() { }

	protected virtual UnityAction get_playOffAnimation() { }

	protected virtual UnityAction get_playOnAnimation() { }

	protected virtual UnityAction get_removeResetToOffStateCallback() { }

	protected virtual UnityAction get_removeResetToOnStateCallback() { }

	protected virtual UnityAction get_reverseOffAnimation() { }

	protected virtual UnityAction get_reverseOnAnimation() { }

	public ReactorSpriteTarget get_spriteTarget() { }

	protected virtual UnityAction get_stopOffAnimation() { }

	protected virtual UnityAction get_stopOnAnimation() { }

	protected virtual void OnDestroy() { }

	private static void ResetAnimation(SpriteAnimation target) { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

