namespace Uncapped;

public class LocalizedAudioStorage
{
	private const string Unset = "<unset>"; //Field offset: 0x0
	[HideInInspector]
	[SerializeField]
	private LocalizedAudioClip _audioClip; //Field offset: 0x10
	private AudioClip _internalAudioClip; //Field offset: 0x18

	public LocalizedAudioClip AudioClip
	{
		 get { } //Length: 5
	}

	public AudioClip InternalAudioClip
	{
		 get { } //Length: 5
	}

	public LocalizedAudioStorage() { }

	public LocalizedAudioClip get_AudioClip() { }

	public AudioClip get_InternalAudioClip() { }

	public bool IsSetupValid() { }

	public void LoadAudioClipToStorage(AudioClip clip) { }

	public AudioClip TryGetAudioClipOrLoadSync() { }

	public void UnloadAudioClip() { }

}

