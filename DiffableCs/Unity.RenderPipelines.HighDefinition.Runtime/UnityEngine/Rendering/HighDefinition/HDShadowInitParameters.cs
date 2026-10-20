namespace UnityEngine.Rendering.HighDefinition;

public struct HDShadowInitParameters
{
	internal struct HDShadowAtlasInitParams
	{
		public int shadowAtlasResolution; //Field offset: 0x0
		public DepthBits shadowAtlasDepthBits; //Field offset: 0x4
		public bool useDynamicViewportRescale; //Field offset: 0x8

		internal static HDShadowAtlasInitParams GetDefault() { }

	}

	internal const int k_DefaultShadowAtlasResolution = 4096; //Field offset: 0x0
	internal const int k_DefaultMaxShadowRequests = 128; //Field offset: 0x0
	internal const DepthBits k_DefaultShadowMapDepthBits = 32; //Field offset: 0x0
	public int maxShadowRequests; //Field offset: 0x0
	public DepthBits directionalShadowsDepthBits; //Field offset: 0x4
	[FormerlySerializedAs("shadowQuality")]
	public HDShadowFilteringQuality shadowFilteringQuality; //Field offset: 0x8
	public HDAreaShadowFilteringQuality areaShadowFilteringQuality; //Field offset: 0xC
	public HDShadowAtlasInitParams punctualLightShadowAtlas; //Field offset: 0x10
	public HDShadowAtlasInitParams areaLightShadowAtlas; //Field offset: 0x1C
	public int cachedPunctualLightShadowAtlas; //Field offset: 0x28
	public int cachedAreaLightShadowAtlas; //Field offset: 0x2C
	public bool allowDirectionalMixedCachedShadows; //Field offset: 0x30
	public IntScalableSetting shadowResolutionDirectional; //Field offset: 0x38
	public IntScalableSetting shadowResolutionPunctual; //Field offset: 0x40
	public IntScalableSetting shadowResolutionArea; //Field offset: 0x48
	public int maxDirectionalShadowMapResolution; //Field offset: 0x50
	public int maxPunctualShadowMapResolution; //Field offset: 0x54
	public int maxAreaShadowMapResolution; //Field offset: 0x58
	public bool supportScreenSpaceShadows; //Field offset: 0x5C
	public int maxScreenSpaceShadowSlots; //Field offset: 0x60
	public ScreenSpaceShadowFormat screenSpaceShadowBufferFormat; //Field offset: 0x64

	internal static HDShadowInitParameters NewDefault() { }

}

