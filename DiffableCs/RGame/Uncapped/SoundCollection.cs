namespace Uncapped;

[CreateAssetMenu(fileName = "SoundCollection", menuName = "Scriptable Objects/Sound/Sound Collection")]
[DefaultMember("Item")]
public class SoundCollection : ScriptableObject
{
	public SoundClip[] SoundClips; //Field offset: 0x18
	[Range(0, 100)]
	[Tooltip("The percent chance it will actually play when requested.")]
	public float ChanceToPlay; //Field offset: 0x20
	public RandomStyle DefaultRandomStyle; //Field offset: 0x24
	[Tooltip("How many clips to play in a row before repeating a clip? (Will automatically clamp Max amount)")]
	public int DontRepeatLastNClips; //Field offset: 0x28
	[Tooltip("Specifies how to handle requests to play this Sound Collection when the result would be more than the specified Limit.")]
	public LimitMode LimitMode; //Field offset: 0x2C
	[FormerlySerializedAs("Limit")]
	[Range(1, 20)]
	[Tooltip("Threshold for activating the limiting rules for this Sound Collection.")]
	public int LimitThreshold; //Field offset: 0x30
	[Range(1, 20)]
	[Tooltip("Limits the maximum number of sounds that can be played simultaneously from this Sound Collection to this value.")]
	public int MaxSoundLimit; //Field offset: 0x34
	public SoundCollectionSettings SoundCollectionSettings; //Field offset: 0x38
	public bool AudioMixerGroupSync; //Field offset: 0x40
	[FormerlySerializedAs("audioMixerGroup")]
	[Tooltip("The Audio Mixer Group this sound plays through.")]
	public AudioMixerGroup AudioMixerGroup; //Field offset: 0x48
	public bool VolumeSync; //Field offset: 0x50
	[Tooltip("-96 to +0 dB")]
	public Vector2 Volume; //Field offset: 0x54
	public bool PitchSync; //Field offset: 0x5C
	[Tooltip("-60 to +36 semitones (-5 to +3 octaves)")]
	public Vector2 Pitch; //Field offset: 0x60
	public bool DelaySync; //Field offset: 0x68
	[Tooltip("Range in milliseconds to delay the sound before playing.")]
	public Vector2 InitialDelay; //Field offset: 0x6C
	public bool PrioritySync; //Field offset: 0x74
	[Range(0, 256)]
	[Tooltip("Lower number = higher priority")]
	public int Priority; //Field offset: 0x78
	public bool StereoPanSync; //Field offset: 0x7C
	[Range(-1, 1)]
	[Tooltip("-1 = left; +1 = right")]
	public float StereoPan; //Field offset: 0x80
	public bool DopplerSync; //Field offset: 0x84
	[Range(0, 5)]
	[Tooltip("DopplerLevel")]
	public float DopplerLevel; //Field offset: 0x88
	public bool SpatialBlendSync; //Field offset: 0x8C
	[Range(0, 1)]
	[Tooltip("0 = completely 2D; 1 = completely 3D")]
	public float SpatialBlend; //Field offset: 0x90
	[HideInInspector]
	public AnimationCurve SpatialBlendCurve; //Field offset: 0x98
	public bool ReverbZoneSync; //Field offset: 0xA0
	[Range(0, 1.1)]
	[Tooltip("Gain settings for reverb, 1.1 = boost")]
	public float ReverbZoneMix; //Field offset: 0xA4
	[HideInInspector]
	public AnimationCurve ReverbZoneCurve; //Field offset: 0xA8
	public bool SpreadSync; //Field offset: 0xB0
	[Range(0, 360)]
	[Tooltip("Spread")]
	public int Spread; //Field offset: 0xB4
	[HideInInspector]
	public AnimationCurve SpreadCurve; //Field offset: 0xB8
	public bool VolumeRolloffSync; //Field offset: 0xC0
	[Tooltip("Volume Rolloff Mode. Logarithmic = imitates life, Linear = more practical")]
	public AudioRolloffMode VolumeRolloffMode; //Field offset: 0xC4
	[Tooltip("Minimum & maximum distance for sound audibility. Minimum is when the volume ceiling stops, maximum is when the volume floor is reached.")]
	public Vector2 VolumeDistance; //Field offset: 0xC8
	[HideInInspector]
	public AnimationCurve VolumeRolloffCurve; //Field offset: 0xD0

	public int Count
	{
		 get { } //Length: 26
	}

	private int DontRepeatLastNClipsMax
	{
		private get { } //Length: 28
	}

	public SoundClip Item
	{
		 get { } //Length: 43
	}

	public bool ReverbZoneCurveIsCustom
	{
		 get { } //Length: 367
	}

	public bool SpatialBlendCurveIsCustom
	{
		 get { } //Length: 367
	}

	public bool SpreadCurveIsCustom
	{
		 get { } //Length: 367
	}

	public Keyframe Volume_FinalFrame
	{
		 get { } //Length: 245
	}

	public Keyframe Volume_MaxFrame
	{
		 get { } //Length: 245
	}

	public Keyframe Volume_MinFrame
	{
		 get { } //Length: 163
	}

	public Keyframe Volume_StartingFrame
	{
		 get { } //Length: 160
	}

	public SoundCollection() { }

	public RefLinqEnumerable<SoundClip, ArrayEnumerator`1<SoundClip>> AsRefSafeEnumerable() { }

	private bool AudioMixerNotNull(AudioMixerGroup mixer) { }

	public RandomCollection BuildRandomCollectionWithClips() { }

	public void CopySettingsTo(SoundCollection other) { }

	public int get_Count() { }

	private int get_DontRepeatLastNClipsMax() { }

	public SoundClip get_Item(int index) { }

	public bool get_ReverbZoneCurveIsCustom() { }

	public bool get_SpatialBlendCurveIsCustom() { }

	public bool get_SpreadCurveIsCustom() { }

	public Keyframe get_Volume_FinalFrame() { }

	public Keyframe get_Volume_MaxFrame() { }

	public Keyframe get_Volume_MinFrame() { }

	public Keyframe get_Volume_StartingFrame() { }

	[ExecuteInEditMode]
	protected void OnValidate() { }

	public void ResetAudio() { }

	public void ResetCalculatedRanges() { }

	protected void ResetPitchSliders() { }

	public void ResetPlaybackChance() { }

	private void ResetReverbZoneKeyframes() { }

	private void ResetSpatialBlendKeyframes() { }

	private void ResetSpreadKeyframes() { }

	private void ResetVolumeKeyframes() { }

	private void SanitizeVolumes() { }

	public bool SyncSoundCollectionSettings() { }

	protected override bool ValidateSoundList(ref string errorMessage) { }

}

