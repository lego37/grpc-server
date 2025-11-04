namespace Uncapped;

public abstract class AudioContainer : ScriptableObject
{
	[Range(0, 100)]
	[Tooltip("The percent chance it will actually play when requested (when referenced as a child)")]
	public float ChanceToPlay; //Field offset: 0x18
	[Tooltip("-60 to +36 semitones (-5 to +3 octaves)")]
	public Vector2 Pitch; //Field offset: 0x1C
	[Tooltip("-96 to +0 dB")]
	public Vector2 Volume; //Field offset: 0x24
	[Tooltip("Should we override default fade-in? (default: 0.1s fade-in)")]
	public bool OverrideFadeIn; //Field offset: 0x2C
	[Range(0, 3000)]
	[Tooltip("Amount of time (in milliseconds) used to override fade-in container.")]
	public float FadeInTimeMilliseconds; //Field offset: 0x30
	[Tooltip("Range in milliseconds to delay the container before playing.")]
	public Vector2 InitialPlayDelay; //Field offset: 0x34
	[Tooltip("Range in milliseconds before another sound can play audibly. (Enabling Play Cooldown will imply only 1 voice is active at a time!)")]
	public Vector2 PlayCooldown; //Field offset: 0x3C
	[Tooltip("Range in milliseconds to offset playback starting position. Will only affect first playback if looped, and will default to start normally if value larger than playback length.")]
	public Vector2 PlaybackOffset; //Field offset: 0x44
	[Tooltip("NOT IMPLEMENTED: Enable to always play back from where previously left off.")]
	public bool ResumeFromPreviousPlay; //Field offset: 0x4C
	[Tooltip("Enable playback offset for each subsequent loop.")]
	public bool EnableLoopPlaybackOffset; //Field offset: 0x4D
	[HideInInspector]
	public bool IsDirty; //Field offset: 0x4E

	public float MaxInitialDelay
	{
		 get { } //Length: 6
	}

	public float MinInitialDelay
	{
		 get { } //Length: 6
	}

	protected AudioContainer() { }

	public abstract AudioContainerState CreateAudioState(AudioManager audioManager, AudioSourceManager audioSourceManager) { }

	public float get_MaxInitialDelay() { }

	public float get_MinInitialDelay() { }

	protected override bool OnlySupportOneSoundCollection(ref string errorMessage, ref Nullable<InfoMessageType>& messageType) { }

	[ExecuteInEditMode]
	protected override void OnValidate() { }

	public abstract float PlayLengthUI() { }

	protected override bool ShowResumeOption() { }

}

