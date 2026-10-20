namespace Uncapped;

public class UnitSFXConfiguration : IAudioConfigurationBase
{
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x10
	private AudioChannelState _audioChannelState; //Field offset: 0x18
	private AudioManager _audioManager; //Field offset: 0x20
	private AudioSourceManager _audioSourceManager; //Field offset: 0x28

	public override AudioChannelState AudioChannelState
	{
		 get { } //Length: 5
	}

	public UnitSFXConfiguration(AudioSourceManager asm, AudioManager am, ClientGlobalConfigDefinition clientGlobalConfig) { }

	public override AudioChannelState get_AudioChannelState() { }

	public override void LimitModeHandling() { }

	public override void OnChannelsCreated() { }

	public override void SetAudioChannelState(AudioChannelState audioChannelState) { }

	private override bool Uncapped.IAudioConfigurationBase.CanPlaySound(Nullable<Int32> audioOwner, AudioContainerState soundState, SoundEventType soundEventType) { }

	private override bool Uncapped.IAudioConfigurationBase.LimitLoop() { }

}

