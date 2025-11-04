namespace Uncapped;

public class SequenceContainerState : AudioContainerState
{
	private List<SequenceClip> _sequenceClips; //Field offset: 0x38
	private PlaybackContextHandle _activePlaybackHandle; //Field offset: 0x40

	public SequenceContainerState(AudioManager audioManager, AudioSourceManager audioSourceManager, SequenceContainer container) { }

	public virtual double Play(PlaybackContext playbackContext, bool isScheduledLoop) { }

	public virtual bool ShouldPlay() { }

}

