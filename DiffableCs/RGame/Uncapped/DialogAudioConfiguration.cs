namespace Uncapped;

public class DialogAudioConfiguration : IAudioConfigurationBase
{
	private int _soundEventLimit; //Field offset: 0x10
	private AudioChannelState _audioChannelState; //Field offset: 0x18
	private AudioManager _audioManager; //Field offset: 0x20

	public override AudioChannelState AudioChannelState
	{
		 get { } //Length: 5
	}

	public DialogAudioConfiguration(AudioManager am) { }

	public override bool CanPlaySound(Nullable<Int32> audioOwner, AudioContainerState soundState, SoundEventType soundEventType) { }

	public override AudioChannelState get_AudioChannelState() { }

	public override void LimitModeHandling() { }

	public override void OnChannelsCreated() { }

	public override void SetAudioChannelState(AudioChannelState audioChannelState) { }

	private override bool Uncapped.IAudioConfigurationBase.LimitLoop() { }

}

