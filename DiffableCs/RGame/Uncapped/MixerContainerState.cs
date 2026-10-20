namespace Uncapped;

public class MixerContainerState : AudioContainerState
{
	private double _timeForReset; //Field offset: 0x38

	public MixerContainerState(AudioManager audioManager, AudioSourceManager audioSourceManager, MixerContainer definition) { }

	private MixerContainer GetDefinition() { }

	public virtual double Play(PlaybackContext playbackContext, bool isScheduledLoop) { }

	public virtual bool ShouldPlay() { }

}

