namespace Doozy.Runtime.UIManager.Audio;

[AddComponentMenu("UI/Components/Addons/UISelectable Audio")]
public class UISelectableAudio : BaseUISelectableAnimator
{
	[SerializeField]
	private AudioSource AudioSource; //Field offset: 0x50
	[SerializeField]
	private AudioClip NormalAudioClip; //Field offset: 0x58
	[SerializeField]
	private AudioClip HighlightedAudioClip; //Field offset: 0x60
	[SerializeField]
	private AudioClip PressedAudioClip; //Field offset: 0x68
	[SerializeField]
	private AudioClip SelectedAudioClip; //Field offset: 0x70
	[SerializeField]
	private AudioClip DisabledAudioClip; //Field offset: 0x78
	[CompilerGenerated]
	private bool <initialized>k__BackingField; //Field offset: 0x80

	public AudioSource audioSource
	{
		 get { } //Length: 5
	}

	public AudioClip disabledAudioClip
	{
		 get { } //Length: 5
	}

	public bool hasAudioSource
	{
		 get { } //Length: 202
	}

	public AudioClip highlightedAudioClip
	{
		 get { } //Length: 5
	}

	private bool initialized
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public AudioClip normalAudioClip
	{
		 get { } //Length: 5
	}

	public AudioClip pressedAudioClip
	{
		 get { } //Length: 5
	}

	public AudioClip selectedAudioClip
	{
		 get { } //Length: 5
	}

	public UISelectableAudio() { }

	public AudioSource get_audioSource() { }

	public AudioClip get_disabledAudioClip() { }

	public bool get_hasAudioSource() { }

	public AudioClip get_highlightedAudioClip() { }

	[CompilerGenerated]
	private bool get_initialized() { }

	public AudioClip get_normalAudioClip() { }

	public AudioClip get_pressedAudioClip() { }

	public AudioClip get_selectedAudioClip() { }

	public virtual bool IsStateEnabled(UISelectionState state) { }

	protected virtual void OnEnable() { }

	public virtual void Play(UISelectionState state) { }

	public virtual void ResetToStartValues(bool forced = false) { }

	[CompilerGenerated]
	private void set_initialized(bool value) { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

