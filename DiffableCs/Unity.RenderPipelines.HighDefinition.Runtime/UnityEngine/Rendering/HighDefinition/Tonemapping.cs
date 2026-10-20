namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Post-processing/Tonemapping", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class Tonemapping : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Specifies the tonemapping algorithm to use for the color grading process.")]
	public TonemappingModeParameter mode; //Field offset: 0x38
	[AdditionalProperty]
	[Tooltip("Whether to use full ACES tonemap instead of an approximation. When outputting to an HDR display, full ACES is always used regardless of this checkbox.")]
	public BoolParameter useFullACES; //Field offset: 0x40
	[Tooltip("Controls the transition between the toe and the mid section of the curve. A value of 0 results in no transition and a value of 1 results in a very hard transition.")]
	public ClampedFloatParameter toeStrength; //Field offset: 0x48
	[Tooltip("Controls how much of the dynamic range is in the toe. Higher values result in longer toes and therefore contain more of the dynamic range.")]
	public ClampedFloatParameter toeLength; //Field offset: 0x50
	[Tooltip("Controls the transition between the midsection and the shoulder of the curve. A value of 0 results in no transition and a value of 1 results in a very hard transition.")]
	public ClampedFloatParameter shoulderStrength; //Field offset: 0x58
	[Tooltip("Sets how many F-stops (EV) to add to the dynamic range of the curve.")]
	public MinFloatParameter shoulderLength; //Field offset: 0x60
	[Tooltip("Controls how much overshoot to add to the shoulder.")]
	public ClampedFloatParameter shoulderAngle; //Field offset: 0x68
	[Tooltip("Sets a gamma correction value that HDRP applies to the whole curve.")]
	public MinFloatParameter gamma; //Field offset: 0x70
	[Tooltip("A custom 3D texture lookup table to apply.")]
	public Texture3DParameter lutTexture; //Field offset: 0x78
	[Tooltip("How much of the lookup texture will contribute to the color grading effect.")]
	public ClampedFloatParameter lutContribution; //Field offset: 0x80
	[AdditionalProperty]
	[Tooltip("Specifies the range reduction mode used when HDR output is enabled and Neutral tonemapping is enabled.")]
	public NeutralRangeReductionModeParameter neutralHDRRangeReductionMode; //Field offset: 0x88
	[Tooltip("Specifies the ACES preset to be used for HDR displays.")]
	public HDRACESPresetParameter acesPreset; //Field offset: 0x90
	[Tooltip("Specifies the fallback tonemapping algorithm to use when outputting to an HDR device, when the main mode is not supported.")]
	public FallbackHDRTonemapParameter fallbackMode; //Field offset: 0x98
	[Tooltip("How much hue we want to preserve. Values closer to 0 try to preserve hue, while as values get closer to 1 hue shifts are reintroduced.")]
	public ClampedFloatParameter hueShiftAmount; //Field offset: 0xA0
	[Tooltip("Whether to use values detected from the output device as paperwhite. This value will often not lead to equivalent images between SDR and HDR. It is suggested to manually set this value.")]
	public BoolParameter detectPaperWhite; //Field offset: 0xA8
	[Tooltip("It controls how bright a paper white surface should be, it also determines the maximum brightness of UI. The scene is also scaled relative to this value. Value in nits.")]
	public ClampedFloatParameter paperWhite; //Field offset: 0xB0
	[Tooltip("Whether to use the minimum and maximum brightness values detected from the output device. It might be worth considering calibrating this values manually if the results are not the desired ones.")]
	public BoolParameter detectBrightnessLimits; //Field offset: 0xB8
	[Tooltip("The minimum brightness (in nits) of the screen. Note that this is assumed to be 0.005 with ACES Tonemap.")]
	public ClampedFloatParameter minNits; //Field offset: 0xC0
	[Tooltip("The maximum brightness (in nits) of the screen. Note that this is assumed to be defined by the preset when ACES Tonemap is used.")]
	public ClampedFloatParameter maxNits; //Field offset: 0xC8

	public Tonemapping() { }

	internal TonemappingMode GetHDRTonemappingMode() { }

	public override bool IsActive() { }

	public bool ValidateLUT() { }

}

