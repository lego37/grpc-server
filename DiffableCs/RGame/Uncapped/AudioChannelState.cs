namespace Uncapped;

public class AudioChannelState
{
	public List<PlaybackContextHandle> ActivePlayback; //Field offset: 0x10
	private IAudioConfigurationBase _audioConfiguration; //Field offset: 0x18
	private AudioManager _audioManager; //Field offset: 0x20

	public AudioChannelState(IAudioConfigurationBase audioConfiguration, AudioManager am) { }

	public void AddSoundEvent(PlaybackContextHandle playbackContext) { }

	public bool CanPlaySound(Nullable<Int32> audioOwner, AudioContainerState soundState, SoundEventType soundEventType) { }

	public bool LimitLoop() { }

	public void LimitModeHandling() { }

	public void OnChannelsCreated() { }

	public void ProcessUpdate() { }

	public void ResetAudio() { }

}

