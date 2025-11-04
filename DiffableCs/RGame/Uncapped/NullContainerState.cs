namespace Uncapped;

public class NullContainerState : AudioContainerState
{

	public NullContainerState(AudioManager audioManager, AudioSourceManager audioSourceManager, AudioContainer definition) { }

	public virtual double Play(PlaybackContext playbackContext, bool isScheduledLoop) { }

	public virtual void ResetAudio() { }

	public virtual bool ShouldPlay() { }

}

