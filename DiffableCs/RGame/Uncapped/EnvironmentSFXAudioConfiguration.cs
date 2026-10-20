namespace Uncapped;

public class EnvironmentSFXAudioConfiguration : IAudioConfigurationBase
{
	private AudioChannelState _audioChannelState; //Field offset: 0x10
	private AudioManager _audioManager; //Field offset: 0x18
	private AudioSourceManager _audioSourceManager; //Field offset: 0x20

	public override AudioChannelState AudioChannelState
	{
		 get { } //Length: 5
	}

	public EnvironmentSFXAudioConfiguration(AudioSourceManager asm, AudioManager am) { }

	public override AudioChannelState get_AudioChannelState() { }

	public override void LimitModeHandling() { }

	public override void OnChannelsCreated() { }

	public override void SetAudioChannelState(AudioChannelState audioChannelState) { }

	private override bool Uncapped.IAudioConfigurationBase.CanPlaySound(Nullable<Int32> audioOwner, AudioContainerState soundState, SoundEventType soundEventType) { }

	private override bool Uncapped.IAudioConfigurationBase.LimitLoop() { }

}

