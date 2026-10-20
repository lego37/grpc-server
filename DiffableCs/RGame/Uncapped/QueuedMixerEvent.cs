namespace Uncapped;

public class QueuedMixerEvent
{
	public MixerSetting[] MixerSettings; //Field offset: 0x10
	public AudioMixer AudioMixer; //Field offset: 0x18

	public QueuedMixerEvent(MixerSetting[] mixerSettings, AudioMixer audioMixer) { }

}

