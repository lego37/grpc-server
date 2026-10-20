namespace Uncapped;

public class RandomContainerState : AudioContainerState
{
	private RandomCollection _randomCollection; //Field offset: 0x38

	public RandomContainerState(AudioManager audioManager, AudioSourceManager audioSourceManager, RandomContainer definition) { }

	public virtual bool ChildrenEndWithParent() { }

	private RandomContainer GetDefinition() { }

	public RandomClip GetNextRandomClip(RandomStyle randomStyle = 5) { }

	public virtual double Play(PlaybackContext playbackContext, bool isScheduledLoop) { }

}

