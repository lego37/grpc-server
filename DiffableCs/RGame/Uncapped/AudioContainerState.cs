namespace Uncapped;

public abstract class AudioContainerState
{
	protected AudioManager _audioManager; //Field offset: 0x10
	protected AudioSourceManager _audioSourceManager; //Field offset: 0x18
	protected AudioContainer _definition; //Field offset: 0x20
	private double _playCooldown; //Field offset: 0x28
	protected float _lastPlayedPlaybackOffset; //Field offset: 0x30
	protected int _preloadsRemaining; //Field offset: 0x34

	public AudioContainer Definition
	{
		 get { } //Length: 5
	}

	public bool IsPreloadComplete
	{
		 get { } //Length: 8
	}

	protected AudioManager Manager
	{
		 get { } //Length: 5
	}

	protected AudioContainerState(AudioManager audioManager, AudioSourceManager audioSourceManager, AudioContainer definition) { }

	public override bool ChildrenEndWithParent() { }

	public AudioContainer get_Definition() { }

	public bool get_IsPreloadComplete() { }

	protected AudioManager get_Manager() { }

	public bool GetLoopPlaybackOffset() { }

	public float GetMaxPlaybackOffset() { }

	public float GetMaxPlayCooldown() { }

	public float GetMinPlaybackOffset() { }

	public float GetMinPlayCooldown() { }

	public double GetPlayCooldown() { }

	public override bool HasLoop() { }

	public abstract double Play(PlaybackContext playbackContext, bool isScheduledLoop) { }

	public override void PlaybackContextRelease(PlaybackContextHandle handleToRelease) { }

	public override void ResetAudio() { }

	public void SetPlayCooldown() { }

	protected override void SetupAudioClip(ActiveAudioSource activeAudioSource, SoundClip soundClip, AudioClip clip, SoundCollectionState soundState, PlaybackContext playbackContext) { }

	public void SetupAudioSource(ActiveAudioSource activeAudioSource, SoundClip soundClip, AudioClip clip, SoundCollectionState soundState, PlaybackContext playbackContext) { }

	protected override void SetupAudioSourceParameters(ActiveAudioSource activeAudioSource, SoundCollectionState soundState) { }

	private void SetupAudioSourceParameters_Audition(ActiveAudioSource activeAudioSource, SoundCollectionState soundState) { }

	protected override bool ShouldDelayContainer() { }

	protected override bool ShouldDelaySoundCollection(SoundCollectionState soundState) { }

	protected override bool ShouldParentContainerDelay(PlaybackContext parentPlayback) { }

	public override bool ShouldPlay() { }

	public bool ShouldPlayCooldown() { }

	public void Stop(PlaybackContext playbackContext) { }

	public override void StopScheduled(PlaybackContext playbackContext, double stopdspTime) { }

}

