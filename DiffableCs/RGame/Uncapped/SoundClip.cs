namespace Uncapped;

public class SoundClip
{
	[HideInInspector]
	[ReadOnly]
	public string Name; //Field offset: 0x10
	public string PlaybackChance; //Field offset: 0x18
	[Range(0, 10000)]
	[Tooltip("Weighting to alter random chance to play")]
	public int Weight; //Field offset: 0x20
	[Tooltip("-60 to +36 semitones (-5 to +3 octaves)")]
	public Vector2 Pitch; //Field offset: 0x24
	[Tooltip("-96 to +0 dB")]
	public Vector2 Volume; //Field offset: 0x2C
	[CompilerGenerated]
	private EventHandler<OnAuditionArgs> AuditionCallback; //Field offset: 0x38
	public AudioClip AudioClip; //Field offset: 0x40

	public event EventHandler<OnAuditionArgs> AuditionCallback
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public SoundClip() { }

	[CompilerGenerated]
	public void add_AuditionCallback(EventHandler<OnAuditionArgs> value) { }

	public void Audition() { }

	public AudioClip GetAudioClip() { }

	private bool IsAudioClipNull() { }

	public bool IsAuditionCallbackValid() { }

	public void PreloadClip() { }

	[CompilerGenerated]
	public void remove_AuditionCallback(EventHandler<OnAuditionArgs> value) { }

	public void ResetAuditionHandler() { }

	public void UnloadClip() { }

}

