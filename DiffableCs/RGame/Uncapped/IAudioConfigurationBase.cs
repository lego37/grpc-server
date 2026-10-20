namespace Uncapped;

public interface IAudioConfigurationBase
{

	public AudioChannelState AudioChannelState
	{
		 get { } //Length: 0
	}

	public bool CanPlaySound(Nullable<Int32> audioOwner, AudioContainerState soundState, SoundEventType soundEventType) { }

	public AudioChannelState get_AudioChannelState() { }

	public bool LimitLoop() { }

	public void LimitModeHandling() { }

	public void OnChannelsCreated() { }

	public void SetAudioChannelState(AudioChannelState audioChannelState) { }

}

