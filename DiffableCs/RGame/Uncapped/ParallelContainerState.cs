namespace Uncapped;

public class ParallelContainerState : AudioContainerState
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public LocalizedSoundCollectionAccess access; //Field offset: 0x10
		public ParallelContainerState <>4__this; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal void <.ctor>b__1(bool _, SoundCollection sc) { }

	}

	private List<SoundCollectionState> _soundStates; //Field offset: 0x38
	protected List<AudioContainerState> _childStates; //Field offset: 0x40

	public ParallelContainerState(AudioManager audioManager, AudioSourceManager audioSourceManager, ParallelContainer definition) { }

	[CompilerGenerated]
	private void <.ctor>g__Add|2_0(SoundCollection soundCollection) { }

	public virtual bool ChildrenEndWithParent() { }

	private ParallelContainer GetDefinition() { }

	public virtual double Play(PlaybackContext playbackContext, bool isScheduled) { }

	public virtual void PlaybackContextRelease(PlaybackContextHandle handleToRelease) { }

	public virtual void ResetAudio() { }

	public virtual bool ShouldPlay() { }

}

