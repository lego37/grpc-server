namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Exposure", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class Exposure : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Specifies the method that HDRP uses to process exposure.")]
	public ExposureModeParameter mode; //Field offset: 0x38
	[Tooltip("Specifies the metering method that HDRP uses the filter the luminance source.")]
	public MeteringModeParameter meteringMode; //Field offset: 0x40
	[Tooltip("Specifies the luminance source that HDRP uses to calculate the current Scene exposure.")]
	public LuminanceSourceParameter luminanceSource; //Field offset: 0x48
	[Tooltip("Sets a static exposure value for Cameras in this Volume.")]
	public FloatParameter fixedExposure; //Field offset: 0x50
	[Tooltip("Sets the compensation that the Camera applies to the calculated exposure value.")]
	public FloatParameter compensation; //Field offset: 0x58
	[Tooltip("Sets the minimum value that the Scene exposure can be set to.")]
	public FloatParameter limitMin; //Field offset: 0x60
	[Tooltip("Sets the maximum value that the Scene exposure can be set to.")]
	public FloatParameter limitMax; //Field offset: 0x68
	[Tooltip("Specifies a curve that remaps the Scene exposure on the x-axis to the exposure you want on the y-axis.")]
	public AnimationCurveParameter curveMap; //Field offset: 0x70
	[Tooltip("Specifies a curve that determines for each current exposure value (x-value) what minimum value is allowed to auto-adaptation (y-axis).")]
	public AnimationCurveParameter limitMinCurveMap; //Field offset: 0x78
	[Tooltip("Specifies a curve that determines for each current exposure value (x-value) what maximum value is allowed to auto-adaptation (y-axis).")]
	public AnimationCurveParameter limitMaxCurveMap; //Field offset: 0x80
	[Header("Adaptation")]
	[Tooltip("Specifies the method that HDRP uses to change the exposure when the Camera moves from dark to light and vice versa.")]
	public AdaptationModeParameter adaptationMode; //Field offset: 0x88
	[Tooltip("Sets the speed at which the exposure changes when the Camera moves from a dark area to a bright area.")]
	public MinFloatParameter adaptationSpeedDarkToLight; //Field offset: 0x90
	[Tooltip("Sets the speed at which the exposure changes when the Camera moves from a bright area to a dark area.")]
	public MinFloatParameter adaptationSpeedLightToDark; //Field offset: 0x98
	[Tooltip("Sets the texture mask to be used to weight the pixels in the buffer for the sake of computing exposure.")]
	public Texture2DParameter weightTextureMask; //Field offset: 0xA0
	[Header("Histogram")]
	[Tooltip("Sets the range of values (in terms of percentages) of the histogram that are accepted while finding a stable average exposure. Anything outside the value is discarded.")]
	public FloatRangeParameter histogramPercentages; //Field offset: 0xA8
	[Tooltip("Sets whether histogram exposure mode will remap the computed exposure with a curve remapping (akin to Curve Remapping mode).")]
	public BoolParameter histogramUseCurveRemapping; //Field offset: 0xB0
	[AdditionalProperty]
	[Tooltip("Sets the desired Mid gray level used by the auto exposure (i.e. to what grey value the auto exposure system maps the average scene luminance).")]
	public TargetMidGrayParameter targetMidGray; //Field offset: 0xB8
	[Header("Procedural Mask")]
	[Tooltip("Sets whether histogram exposure mode will remap the computed exposure with a curve remapping (akin to Curve Remapping mode).")]
	public BoolParameter centerAroundExposureTarget; //Field offset: 0xC0
	public NoInterpVector2Parameter proceduralCenter; //Field offset: 0xC8
	public NoInterpVector2Parameter proceduralRadii; //Field offset: 0xD0
	[AdditionalProperty]
	[Tooltip("All pixels below this threshold (in EV100 units) will be assigned a weight of 0 in the metering mask.")]
	public FloatParameter maskMinIntensity; //Field offset: 0xD8
	[AdditionalProperty]
	[Tooltip("All pixels above this threshold (in EV100 units) will be assigned a weight of 0 in the metering mask.")]
	public FloatParameter maskMaxIntensity; //Field offset: 0xE0
	public NoInterpMinFloatParameter proceduralSoftness; //Field offset: 0xE8

	public Exposure() { }

	public override bool IsActive() { }

}

