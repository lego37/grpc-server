namespace Doozy.Runtime.UIManager.Audio;

[AddComponentMenu("UI/Components/Addons/UIToggle Audio")]
public class UIToggleAudio : BaseUIToggleAnimator
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static UnityAction <>9__24_0; //Field offset: 0x8
		public static UnityAction <>9__26_0; //Field offset: 0x10
		public static UnityAction <>9__32_0; //Field offset: 0x18
		public static UnityAction <>9__34_0; //Field offset: 0x20
		public static UnityAction <>9__36_0; //Field offset: 0x28
		public static UnityAction <>9__38_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal void <get_addResetToOffStateCallback>b__36_0() { }

		internal void <get_addResetToOnStateCallback>b__32_0() { }

		internal void <get_instantPlayOffAnimation>b__26_0() { }

		internal void <get_instantPlayOnAnimation>b__24_0() { }

		internal void <get_removeResetToOffStateCallback>b__38_0() { }

		internal void <get_removeResetToOnStateCallback>b__34_0() { }

	}

	[SerializeField]
	private AudioSource AudioSource; //Field offset: 0x50
	[SerializeField]
	private AudioClip OnAudioClip; //Field offset: 0x58
	[SerializeField]
	private AudioClip OffAudioClip; //Field offset: 0x60

	protected virtual UnityAction addResetToOffStateCallback
	{
		 get { } //Length: 318
	}

	protected virtual UnityAction addResetToOnStateCallback
	{
		 get { } //Length: 318
	}

	public AudioSource audioSource
	{
		 get { } //Length: 5
	}

	public bool hasAudioSource
	{
		 get { } //Length: 202
	}

	protected virtual UnityAction instantPlayOffAnimation
	{
		 get { } //Length: 318
	}

	protected virtual UnityAction instantPlayOnAnimation
	{
		 get { } //Length: 318
	}

	protected virtual bool offAnimationIsActive
	{
		 get { } //Length: 351
	}

	public AudioClip offAudioClip
	{
		 get { } //Length: 5
	}

	protected virtual bool onAnimationIsActive
	{
		 get { } //Length: 351
	}

	public AudioClip onAudioClip
	{
		 get { } //Length: 5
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

	protected virtual UnityAction stopOffAnimation
	{
		 get { } //Length: 113
	}

	protected virtual UnityAction stopOnAnimation
	{
		 get { } //Length: 113
	}

	public UIToggleAudio() { }

	[CompilerGenerated]
	private void <get_playOffAnimation>b__18_0() { }

	[CompilerGenerated]
	private void <get_playOnAnimation>b__16_0() { }

	[CompilerGenerated]
	private void <get_reverseOffAnimation>b__22_0() { }

	[CompilerGenerated]
	private void <get_reverseOnAnimation>b__20_0() { }

	[CompilerGenerated]
	private void <get_stopOffAnimation>b__30_0() { }

	[CompilerGenerated]
	private void <get_stopOnAnimation>b__28_0() { }

	protected virtual UnityAction get_addResetToOffStateCallback() { }

	protected virtual UnityAction get_addResetToOnStateCallback() { }

	public AudioSource get_audioSource() { }

	public bool get_hasAudioSource() { }

	protected virtual UnityAction get_instantPlayOffAnimation() { }

	protected virtual UnityAction get_instantPlayOnAnimation() { }

	protected virtual bool get_offAnimationIsActive() { }

	public AudioClip get_offAudioClip() { }

	protected virtual bool get_onAnimationIsActive() { }

	public AudioClip get_onAudioClip() { }

	protected virtual UnityAction get_playOffAnimation() { }

	protected virtual UnityAction get_playOnAnimation() { }

	protected virtual UnityAction get_removeResetToOffStateCallback() { }

	protected virtual UnityAction get_removeResetToOnStateCallback() { }

	protected virtual UnityAction get_reverseOffAnimation() { }

	protected virtual UnityAction get_reverseOnAnimation() { }

	protected virtual UnityAction get_stopOffAnimation() { }

	protected virtual UnityAction get_stopOnAnimation() { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

