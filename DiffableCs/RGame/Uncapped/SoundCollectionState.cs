namespace Uncapped;

public class SoundCollectionState
{
	private AudioManager _audioManager; //Field offset: 0x10
	private AudioSourceManager _audioSourceManager; //Field offset: 0x18
	private SoundCollection _definition; //Field offset: 0x20
	private RandomCollection _randomCollection; //Field offset: 0x28
	private Transform _mainListener; //Field offset: 0x30
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x38
	private SparseDataSet<PlaybackContextHandle> _globalPlaybackContexts; //Field offset: 0x40
	private SparseSet _tempFinishedPlaybackContext; //Field offset: 0x48

	public SoundCollectionState(AudioManager am, AudioSourceManager audioSourceManager, Transform listener, SoundCollection definition, ClientGlobalConfigDefinition clientGlobalConfig) { }

	public void AddPlayerContext(PlaybackContextHandle parent) { }

	public AudioMixerGroup GetAudioMixerGroup() { }

	public AnimationCurve GetCustomReverbMixZoneCurve() { }

	public AnimationCurve GetCustomSpatialBlendCurve() { }

	public AnimationCurve GetCustomSpreadCurve() { }

	public AnimationCurve GetCustomVolumeRolloffCurve() { }

	public float GetDopplerLevel() { }

	public float GetInitialPlayMaxDelay() { }

	public float GetInitialPlayMinDelay() { }

	public int GetMaxDistance() { }

	public int GetMinDistance() { }

	public string GetName() { }

	private ActiveAudioSource GetNextLatestEndTimeAudioSourceId() { }

	public SoundClip GetNextSoundClip(RandomStyle randomStyle = 5) { }

	public float GetPitchMaxSemitones() { }

	public float GetPitchMinSemitones() { }

	public int GetPriority() { }

	public float GetReverbZoneMix() { }

	public float GetSpatialBlend() { }

	public int GetSpread() { }

	public float GetStereoPan() { }

	public float GetVolumeMaxDecibels() { }

	public float GetVolumeMinDecibels() { }

	public AudioRolloffMode GetVolumeRolloffMode() { }

	private bool HandleLimitMode(PlaybackContext targetContext) { }

	public bool IsReverbZoneMixCustomCurve() { }

	public bool IsSpatialBlendCustomCurve() { }

	public bool IsSpreadCustomCurve() { }

	private bool LimitModeFurthest(PlaybackContext targetContext) { }

	private bool LimitModePrevent() { }

	private bool LimitModeStompOldest() { }

	public void PlaybackContextRelease(PlaybackContextHandle playBackContextRelease) { }

	public void ResetAudio() { }

	public void ResetState() { }

	public bool ShouldPlay(bool applyLimit, PlaybackContext playbackContext) { }

}

