namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Post-processing/Depth Of Field", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class DepthOfField : VolumeComponentWithQuality, IPostProcessComponent
{
	internal static Vector2 s_HighQualityAdaptiveSamplingWeights; //Field offset: 0x0
	internal static Vector2 s_LowQualityAdaptiveSamplingWeights; //Field offset: 0x8
	[Tooltip("Specifies the mode that HDRP uses to set the focus for the depth of field effect.")]
	public DepthOfFieldModeParameter focusMode; //Field offset: 0x40
	[Tooltip("The distance to the focus plane from the Camera.")]
	public MinFloatParameter focusDistance; //Field offset: 0x48
	[Tooltip("Specifies where to read the focus distance from..")]
	public FocusDistanceModeParameter focusDistanceMode; //Field offset: 0x50
	[Header("Near Range")]
	[Tooltip("Sets the distance from the Camera at which the near field blur begins to decrease in intensity.")]
	public MinFloatParameter nearFocusStart; //Field offset: 0x58
	[Tooltip("Sets the distance from the Camera at which the near field does not blur anymore.")]
	public MinFloatParameter nearFocusEnd; //Field offset: 0x60
	[Header("Far Range")]
	[Tooltip("Sets the distance from the Camera at which the far field starts blurring.")]
	public MinFloatParameter farFocusStart; //Field offset: 0x68
	[Tooltip("Sets the distance from the Camera at which the far field blur reaches its maximum blur radius.")]
	public MinFloatParameter farFocusEnd; //Field offset: 0x70
	[FormerlySerializedAs("nearSampleCount")]
	[Header("Near Blur")]
	[SerializeField]
	[Tooltip("Sets the number of samples to use for the near field.")]
	private ClampedIntParameter m_NearSampleCount; //Field offset: 0x78
	[FormerlySerializedAs("nearMaxBlur")]
	[SerializeField]
	[Tooltip("Sets the maximum radius the near blur can reach.")]
	private ClampedFloatParameter m_NearMaxBlur; //Field offset: 0x80
	[FormerlySerializedAs("farSampleCount")]
	[Header("Far Blur")]
	[SerializeField]
	[Tooltip("Sets the number of samples to use for the far field.")]
	private ClampedIntParameter m_FarSampleCount; //Field offset: 0x88
	[FormerlySerializedAs("farMaxBlur")]
	[SerializeField]
	[Tooltip("Sets the maximum radius the far blur can reach.")]
	private ClampedFloatParameter m_FarMaxBlur; //Field offset: 0x90
	[AdditionalProperty]
	[FormerlySerializedAs("resolution")]
	[Header("Advanced Tweaks")]
	[SerializeField]
	[Tooltip("Specifies the resolution at which HDRP processes the depth of field effect.")]
	private DepthOfFieldResolutionParameter m_Resolution; //Field offset: 0x98
	[AdditionalProperty]
	[FormerlySerializedAs("highQualityFiltering")]
	[SerializeField]
	[Tooltip("When enabled, HDRP uses bicubic instead of bilinear filtering for the depth of field effect. Also conceals tiling artifacts in the physically-based mode.")]
	private BoolParameter m_HighQualityFiltering; //Field offset: 0xA0
	[AdditionalProperty]
	[SerializeField]
	[Tooltip("When enabled, HDRP uses a more accurate but slower physically based algorithm to compute the depth of field effect.")]
	private BoolParameter m_PhysicallyBased; //Field offset: 0xA8
	[AdditionalProperty]
	[SerializeField]
	[Tooltip("Adjust near blur CoC based on depth distance when manual, non-physical mode is used.")]
	private BoolParameter m_LimitManualRangeNearBlur; //Field offset: 0xB0

	public float farMaxBlur
	{
		 get { } //Length: 128
		 set { } //Length: 42
	}

	public int farSampleCount
	{
		 get { } //Length: 126
		 set { } //Length: 42
	}

	public bool highQualityFiltering
	{
		 get { } //Length: 130
		 set { } //Length: 42
	}

	public bool limitManualRangeNearBlur
	{
		 get { } //Length: 140
		 set { } //Length: 42
	}

	public float nearMaxBlur
	{
		 get { } //Length: 128
		 set { } //Length: 42
	}

	public int nearSampleCount
	{
		 get { } //Length: 123
		 set { } //Length: 39
	}

	public bool physicallyBased
	{
		 get { } //Length: 130
		 set { } //Length: 42
	}

	public DepthOfFieldResolution resolution
	{
		 get { } //Length: 126
		 set { } //Length: 42
	}

	private static DepthOfField() { }

	public DepthOfField() { }

	public float get_farMaxBlur() { }

	public int get_farSampleCount() { }

	public bool get_highQualityFiltering() { }

	public bool get_limitManualRangeNearBlur() { }

	public float get_nearMaxBlur() { }

	public int get_nearSampleCount() { }

	public bool get_physicallyBased() { }

	public DepthOfFieldResolution get_resolution() { }

	public override bool IsActive() { }

	public bool IsFarLayerActive() { }

	public bool IsNearLayerActive() { }

	public void set_farMaxBlur(float value) { }

	public void set_farSampleCount(int value) { }

	public void set_highQualityFiltering(bool value) { }

	public void set_limitManualRangeNearBlur(bool value) { }

	public void set_nearMaxBlur(float value) { }

	public void set_nearSampleCount(int value) { }

	public void set_physicallyBased(bool value) { }

	public void set_resolution(DepthOfFieldResolution value) { }

}

