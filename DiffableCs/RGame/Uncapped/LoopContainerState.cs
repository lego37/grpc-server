namespace Uncapped;

public class LoopContainerState : AudioContainerState
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public LoopContainerState <>4__this; //Field offset: 0x10
		public LocalizedSoundCollectionAccess access; //Field offset: 0x18

		public <>c__DisplayClass12_0() { }

		internal void <.ctor>b__0(bool _, SoundCollection sc) { }

	}

	private SoundCollectionState _soundState; //Field offset: 0x38

	public LoopContainer LoopContainerDef
	{
		 get { } //Length: 131
	}

	public SoundCollectionState SoundCollectionState
	{
		 get { } //Length: 5
	}

	public LoopContainerState(AudioManager audioManager, AudioSourceManager audioSourceManager, LoopContainer definition) { }

	public LoopContainer get_LoopContainerDef() { }

	public SoundCollectionState get_SoundCollectionState() { }

	public AudioContainer GetDefinition() { }

	public bool GetLoopOverride() { }

	public double GetLoopTime(PlaybackContext playbackContext) { }

	public float GetMaxLoopDelay() { }

	public float GetMaxLoopOverride() { }

	public float GetMinLoopDelay() { }

	public float GetMinLoopOverride() { }

	public virtual bool HasLoop() { }

	public virtual double Play(PlaybackContext playbackContext, bool isScheduledLoop) { }

	public virtual void PlaybackContextRelease(PlaybackContextHandle handleToRelease) { }

	public virtual void ResetAudio() { }

	public virtual bool ShouldPlay() { }

	public bool ShouldPlayLoop(PlaybackContext playbackContext) { }

	public void TryPlay(PlaybackContext playbackContext) { }

}

