namespace UnityEngine.Rendering.HighDefinition;

public sealed class GlobalLightingQualitySettings
{
	private static int s_QualitySettingCount; //Field offset: 0x0
	[Range(2, 32)]
	public Int32[] AOStepCount; //Field offset: 0x10
	public Boolean[] AOFullRes; //Field offset: 0x18
	[Range(16, 256)]
	public Int32[] AOMaximumRadiusPixels; //Field offset: 0x20
	public Boolean[] AOBilateralUpsample; //Field offset: 0x28
	[Range(1, 6)]
	public Int32[] AODirectionCount; //Field offset: 0x30
	[Range(4, 64)]
	public Int32[] ContactShadowSampleCount; //Field offset: 0x38
	[Min(0)]
	public Int32[] SSRMaxRaySteps; //Field offset: 0x40
	[Min(0)]
	public Int32[] SSGIRaySteps; //Field offset: 0x48
	public Boolean[] SSGIDenoise; //Field offset: 0x50
	public Boolean[] SSGIHalfResDenoise; //Field offset: 0x58
	public Single[] SSGIDenoiserRadius; //Field offset: 0x60
	public Boolean[] SSGISecondDenoise; //Field offset: 0x68
	[Min(0.01)]
	public Single[] RTAORayLength; //Field offset: 0x70
	[Range(1, 64)]
	public Int32[] RTAOSampleCount; //Field offset: 0x78
	public Boolean[] RTAODenoise; //Field offset: 0x80
	[Range(0.001, 1)]
	public Single[] RTAODenoiserRadius; //Field offset: 0x88
	[Min(0.01)]
	public Single[] RTGIRayLength; //Field offset: 0x90
	public Boolean[] RTGIFullResolution; //Field offset: 0x98
	[Range(0.001, 10)]
	public Single[] RTGIClampValue; //Field offset: 0xA0
	[Min(0)]
	public Int32[] RTGIRaySteps; //Field offset: 0xA8
	public Boolean[] RTGIDenoise; //Field offset: 0xB0
	public Boolean[] RTGIHalfResDenoise; //Field offset: 0xB8
	[Range(0.001, 1)]
	public Single[] RTGIDenoiserRadius; //Field offset: 0xC0
	public Boolean[] RTGISecondDenoise; //Field offset: 0xC8
	[Range(0, 1)]
	public Single[] RTRMinSmoothness; //Field offset: 0xD0
	[Range(0, 1)]
	public Single[] RTRSmoothnessFadeStart; //Field offset: 0xD8
	[Min(0.01)]
	public Single[] RTRRayLength; //Field offset: 0xE0
	[Range(0.001, 10)]
	public Single[] RTRClampValue; //Field offset: 0xE8
	public Boolean[] RTRFullResolution; //Field offset: 0xF0
	[Min(0)]
	public Int32[] RTRRayMaxIterations; //Field offset: 0xF8
	public Boolean[] RTRDenoise; //Field offset: 0x100
	[Range(1, 32)]
	public Int32[] RTRDenoiserRadius; //Field offset: 0x108
	public Boolean[] RTRSmoothDenoising; //Field offset: 0x110
	public FogControl[] Fog_ControlMode; //Field offset: 0x118
	[Range(0, 1)]
	public Single[] Fog_Budget; //Field offset: 0x120
	[Range(0, 1)]
	public Single[] Fog_DepthRatio; //Field offset: 0x128

	private static GlobalLightingQualitySettings() { }

	internal GlobalLightingQualitySettings() { }

	internal static GlobalLightingQualitySettings NewDefault() { }

}

