namespace UnityEngine.Rendering.HighDefinition;

public sealed class GlobalPostProcessingQualitySettings
{
	private static int s_QualitySettingCount; //Field offset: 0x0
	[Range(3, 8)]
	public Int32[] NearBlurSampleCount; //Field offset: 0x10
	[Range(0, 8)]
	public Single[] NearBlurMaxRadius; //Field offset: 0x18
	[Range(3, 16)]
	public Int32[] FarBlurSampleCount; //Field offset: 0x20
	[Range(0, 16)]
	public Single[] FarBlurMaxRadius; //Field offset: 0x28
	public DepthOfFieldResolution[] DoFResolution; //Field offset: 0x30
	public Boolean[] DoFHighQualityFiltering; //Field offset: 0x38
	public Boolean[] DoFPhysicallyBased; //Field offset: 0x40
	public Boolean[] LimitManualRangeNearBlur; //Field offset: 0x48
	[Min(2)]
	public Int32[] MotionBlurSampleCount; //Field offset: 0x50
	public BloomResolution[] BloomRes; //Field offset: 0x58
	public Boolean[] BloomHighQualityFiltering; //Field offset: 0x60
	public Boolean[] BloomHighQualityPrefiltering; //Field offset: 0x68
	[Range(3, 24)]
	public Int32[] ChromaticAberrationMaxSamples; //Field offset: 0x70

	private static GlobalPostProcessingQualitySettings() { }

	internal GlobalPostProcessingQualitySettings() { }

	internal static GlobalPostProcessingQualitySettings NewDefault() { }

}

