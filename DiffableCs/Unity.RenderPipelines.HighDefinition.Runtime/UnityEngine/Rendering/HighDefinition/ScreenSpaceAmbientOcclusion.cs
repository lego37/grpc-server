namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Lighting/Ambient Occlusion", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class ScreenSpaceAmbientOcclusion : VolumeComponentWithQuality
{
	public BoolParameter rayTracing; //Field offset: 0x40
	public ClampedFloatParameter intensity; //Field offset: 0x48
	public ClampedFloatParameter directLightingStrength; //Field offset: 0x50
	public ClampedFloatParameter radius; //Field offset: 0x58
	public ClampedFloatParameter spatialBilateralAggressiveness; //Field offset: 0x60
	public BoolParameter temporalAccumulation; //Field offset: 0x68
	public ClampedFloatParameter ghostingReduction; //Field offset: 0x70
	public ClampedFloatParameter blurSharpness; //Field offset: 0x78
	public LayerMaskParameter layerMask; //Field offset: 0x80
	[AdditionalProperty]
	public ClampedFloatParameter specularOcclusion; //Field offset: 0x88
	[AdditionalProperty]
	public BoolParameter occluderMotionRejection; //Field offset: 0x90
	[AdditionalProperty]
	public BoolParameter receiverMotionRejection; //Field offset: 0x98
	[FormerlySerializedAs("stepCount")]
	[SerializeField]
	private ClampedIntParameter m_StepCount; //Field offset: 0xA0
	[FormerlySerializedAs("fullResolution")]
	[SerializeField]
	private BoolParameter m_FullResolution; //Field offset: 0xA8
	[FormerlySerializedAs("maximumRadiusInPixels")]
	[SerializeField]
	private ClampedIntParameter m_MaximumRadiusInPixels; //Field offset: 0xB0
	[AdditionalProperty]
	[FormerlySerializedAs("bilateralUpsample")]
	[SerializeField]
	private BoolParameter m_BilateralUpsample; //Field offset: 0xB8
	[FormerlySerializedAs("directionCount")]
	[SerializeField]
	private ClampedIntParameter m_DirectionCount; //Field offset: 0xC0
	[FormerlySerializedAs("rayLength")]
	[SerializeField]
	private MinFloatParameter m_RayLength; //Field offset: 0xC8
	[FormerlySerializedAs("sampleCount")]
	[SerializeField]
	private ClampedIntParameter m_SampleCount; //Field offset: 0xD0
	[FormerlySerializedAs("denoise")]
	[SerializeField]
	private BoolParameter m_Denoise; //Field offset: 0xD8
	[FormerlySerializedAs("denoiserRadius")]
	[SerializeField]
	private ClampedFloatParameter m_DenoiserRadius; //Field offset: 0xE0

	public bool bilateralUpsample
	{
		 get { } //Length: 152
		 set { } //Length: 42
	}

	public bool denoise
	{
		 get { } //Length: 155
		 set { } //Length: 42
	}

	public float denoiserRadius
	{
		 get { } //Length: 153
		 set { } //Length: 42
	}

	public int directionCount
	{
		 get { } //Length: 148
		 set { } //Length: 42
	}

	public bool fullResolution
	{
		 get { } //Length: 152
		 set { } //Length: 42
	}

	public int maximumRadiusInPixels
	{
		 get { } //Length: 148
		 set { } //Length: 42
	}

	public float rayLength
	{
		 get { } //Length: 150
		 set { } //Length: 42
	}

	public int sampleCount
	{
		 get { } //Length: 148
		 set { } //Length: 42
	}

	public int stepCount
	{
		 get { } //Length: 148
		 set { } //Length: 42
	}

	public ScreenSpaceAmbientOcclusion() { }

	public bool get_bilateralUpsample() { }

	public bool get_denoise() { }

	public float get_denoiserRadius() { }

	public int get_directionCount() { }

	public bool get_fullResolution() { }

	public int get_maximumRadiusInPixels() { }

	public float get_rayLength() { }

	public int get_sampleCount() { }

	public int get_stepCount() { }

	public void set_bilateralUpsample(bool value) { }

	public void set_denoise(bool value) { }

	public void set_denoiserRadius(float value) { }

	public void set_directionCount(int value) { }

	public void set_fullResolution(bool value) { }

	public void set_maximumRadiusInPixels(int value) { }

	public void set_rayLength(float value) { }

	public void set_sampleCount(int value) { }

	public void set_stepCount(int value) { }

}

