namespace Uncapped;

public class AlertAudioConfiguration : IAudioConfigurationBase
{
	private int _soundEventLimit; //Field offset: 0x10
	private AudioChannelType _channelType; //Field offset: 0x14
	private AudioManager _audioManager; //Field offset: 0x18
	private AudioChannelState _audioChannelState; //Field offset: 0x20
	private AudioChannelState _priorityACS; //Field offset: 0x28
	private AudioSourceManager _audioSourceManager; //Field offset: 0x30

	public override AudioChannelState AudioChannelState
	{
		 get { } //Length: 5
	}

	public AlertAudioConfiguration(AudioManager am, AudioChannelType chanType, AudioSourceManager asm) { }

	public override bool CanPlaySound(Nullable<Int32> audioOwner, AudioContainerState soundState, SoundEventType soundEventType) { }

	public override AudioChannelState get_AudioChannelState() { }

	public override void LimitModeHandling() { }

	public override void OnChannelsCreated() { }

	public bool PriorityChannelHasActivePlayback() { }

	public override void SetAudioChannelState(AudioChannelState audioChannelState) { }

	private override bool Uncapped.IAudioConfigurationBase.LimitLoop() { }

}

