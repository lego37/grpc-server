namespace Uncapped;

public class AudioContainerPlayable : PlayableBehaviour
{
	public AudioContainer AudioContainer; //Field offset: 0x10
	public AudioChannelType AudioChannelType; //Field offset: 0x18
	public SoundEventType SoundEventType; //Field offset: 0x1C
	public IAudioManager AudioManager; //Field offset: 0x20
	private AudioOwner _audioOwner; //Field offset: 0x28

	public AudioContainerPlayable() { }

	public virtual void OnBehaviourPause(Playable playable, FrameData info) { }

	public virtual void OnBehaviourPlay(Playable playable, FrameData info) { }

	public virtual void OnGraphStop(Playable playable) { }

}

