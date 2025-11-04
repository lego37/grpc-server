namespace Doozy.Runtime.UIManager.Visual;

[AddComponentMenu("UI/Components/Addons/UIToggle SpriteSwapper")]
public class UIToggleSpriteSwapper : BaseUIToggleAnimator
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static UnityAction <>9__30_0; //Field offset: 0x8
		public static UnityAction <>9__32_0; //Field offset: 0x10
		public static UnityAction <>9__34_0; //Field offset: 0x18
		public static UnityAction <>9__36_0; //Field offset: 0x20
		public static UnityAction <>9__38_0; //Field offset: 0x28
		public static UnityAction <>9__40_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal void <get_addResetToOffStateCallback>b__38_0() { }

		internal void <get_addResetToOnStateCallback>b__34_0() { }

		internal void <get_removeResetToOffStateCallback>b__40_0() { }

		internal void <get_removeResetToOnStateCallback>b__36_0() { }

		internal void <get_stopOffAnimation>b__32_0() { }

		internal void <get_stopOnAnimation>b__30_0() { }

	}

	[SerializeField]
	private ReactorSpriteTarget SpriteTarget; //Field offset: 0x50
	[SerializeField]
	private Sprite OnSprite; //Field offset: 0x58
	[SerializeField]
	private Sprite OffSprite; //Field offset: 0x60

	protected virtual UnityAction addResetToOffStateCallback
	{
		 get { } //Length: 318
	}

	protected virtual UnityAction addResetToOnStateCallback
	{
		 get { } //Length: 318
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

	protected virtual bool offAnimationIsActive
	{
		 get { } //Length: 563
	}

	public Sprite offSprite
	{
		 get { } //Length: 5
		 set { } //Length: 225
	}

	protected virtual bool onAnimationIsActive
	{
		 get { } //Length: 563
	}

	public Sprite onSprite
	{
		 get { } //Length: 5
		 set { } //Length: 225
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
		 get { } //Length: 318
	}

	protected virtual UnityAction removeResetToOnStateCallback
	{
		 get { } //Length: 318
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
		 get { } //Length: 318
	}

	protected virtual UnityAction stopOnAnimation
	{
		 get { } //Length: 318
	}

	public UIToggleSpriteSwapper() { }

	[CompilerGenerated]
	private void <get_instantPlayOffAnimation>b__28_0() { }

	[CompilerGenerated]
	private void <get_instantPlayOnAnimation>b__26_0() { }

	[CompilerGenerated]
	private void <get_playOffAnimation>b__20_0() { }

	[CompilerGenerated]
	private void <get_playOnAnimation>b__18_0() { }

	[CompilerGenerated]
	private void <get_reverseOffAnimation>b__24_0() { }

	[CompilerGenerated]
	private void <get_reverseOnAnimation>b__22_0() { }

	protected virtual void Awake() { }

	public void FindTarget() { }

	protected virtual UnityAction get_addResetToOffStateCallback() { }

	protected virtual UnityAction get_addResetToOnStateCallback() { }

	public bool get_hasSpriteTarget() { }

	protected virtual UnityAction get_instantPlayOffAnimation() { }

	protected virtual UnityAction get_instantPlayOnAnimation() { }

	protected virtual bool get_offAnimationIsActive() { }

	public Sprite get_offSprite() { }

	protected virtual bool get_onAnimationIsActive() { }

	public Sprite get_onSprite() { }

	protected virtual UnityAction get_playOffAnimation() { }

	protected virtual UnityAction get_playOnAnimation() { }

	protected virtual UnityAction get_removeResetToOffStateCallback() { }

	protected virtual UnityAction get_removeResetToOnStateCallback() { }

	protected virtual UnityAction get_reverseOffAnimation() { }

	protected virtual UnityAction get_reverseOnAnimation() { }

	public ReactorSpriteTarget get_spriteTarget() { }

	protected virtual UnityAction get_stopOffAnimation() { }

	protected virtual UnityAction get_stopOnAnimation() { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public void set_offSprite(Sprite value) { }

	public void set_onSprite(Sprite value) { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

