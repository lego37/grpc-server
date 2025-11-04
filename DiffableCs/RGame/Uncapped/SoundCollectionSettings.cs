namespace Uncapped;

[CreateAssetMenu(fileName = "SoundCollectionSettings", menuName = "Scriptable Objects/Sound/Sound Collection Settings")]
public class SoundCollectionSettings : ScriptableObject
{
	[FormerlySerializedAs("audioMixerGroup")]
	[Tooltip("The Audio Mixer Group this sound plays through.")]
	public AudioMixerGroup AudioMixerGroup; //Field offset: 0x18
	[Tooltip("-96 to +0 dB")]
	public Vector2 Volume; //Field offset: 0x20
	[Tooltip("-60 to +36 semitones (-5 to +3 octaves)")]
	public Vector2 Pitch; //Field offset: 0x28
	[Tooltip("Range in milliseconds to delay the sound before playing.")]
	public Vector2 InitialDelay; //Field offset: 0x30
	[Range(0, 256)]
	[Tooltip("Lower number = higher priority")]
	public int Priority; //Field offset: 0x38
	[Range(-1, 1)]
	[Tooltip("-1 = left; +1 = right")]
	public float StereoPan; //Field offset: 0x3C
	[Range(0, 5)]
	[Tooltip("DopplerLevel")]
	public float DopplerLevel; //Field offset: 0x40
	[Range(0, 1)]
	[Tooltip("0 = completely 2D; 1 = completely 3D")]
	public float SpatialBlend; //Field offset: 0x44
	[HideInInspector]
	public AnimationCurve SpatialBlendCurve; //Field offset: 0x48
	[Range(0, 1.1)]
	[Tooltip("Gain settings for reverb, 1.1 = boost")]
	public float ReverbZoneMix; //Field offset: 0x50
	[HideInInspector]
	public AnimationCurve ReverbZoneCurve; //Field offset: 0x58
	[Range(0, 360)]
	[Tooltip("Spread")]
	public int Spread; //Field offset: 0x60
	[HideInInspector]
	public AnimationCurve SpreadCurve; //Field offset: 0x68
	[Tooltip("Volume Rolloff Mode. Logarithmic = imitates life, Linear = more practical")]
	public AudioRolloffMode VolumeRolloffMode; //Field offset: 0x70
	[Tooltip("Minimum & maximum distance for sound audibility. Minimum is when the volume ceiling stops, maximum is when the volume floor is reached.")]
	public Vector2 VolumeDistance; //Field offset: 0x74
	[HideInInspector]
	public AnimationCurve VolumeRolloffCurve; //Field offset: 0x80

	public bool ReverbZoneCurveIsCustom
	{
		 get { } //Length: 358
	}

	public bool SpatialBlendCurveIsCustom
	{
		 get { } //Length: 358
	}

	public bool SpreadCurveIsCustom
	{
		 get { } //Length: 358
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

	public SoundCollectionSettings() { }

	private bool AudioMixerNotNull(AudioMixerGroup mixer) { }

	public bool get_ReverbZoneCurveIsCustom() { }

	public bool get_SpatialBlendCurveIsCustom() { }

	public bool get_SpreadCurveIsCustom() { }

	public Keyframe get_Volume_FinalFrame() { }

	public Keyframe get_Volume_MaxFrame() { }

	public Keyframe get_Volume_MinFrame() { }

	public Keyframe get_Volume_StartingFrame() { }

	[ExecuteInEditMode]
	protected void OnValidate() { }

	private void ResetReverbZoneKeyframes() { }

	private void ResetSpatialBlendKeyframes() { }

	private void ResetSpreadKeyframes() { }

	private void ResetVolumeKeyframes() { }

	public void SanitizeVolumes() { }

}

