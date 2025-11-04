namespace Uncapped.Signals;

public struct LooseAudioSignal
{
	public AudioOwner AudioOwner; //Field offset: 0x0
	public AudioContainer AudioContainer; //Field offset: 0x8
	public AudioChannelType AudioChannelType; //Field offset: 0x10
	public SoundEventType SoundEventType; //Field offset: 0x14

	public LooseAudioSignal(AudioOwner audioOwner, AudioContainer audioContainer, AudioChannelType audioChannelType = 0, SoundEventType soundEventType = 0) { }

}

