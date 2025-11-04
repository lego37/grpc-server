namespace UnityEngine.Rendering.HighDefinition;

public struct GlobalLightLoopSettings
{
	internal static readonly GlobalLightLoopSettings default; //Field offset: 0x0
	[FormerlySerializedAs("cookieSize")]
	public CookieAtlasResolution cookieAtlasSize; //Field offset: 0x0
	public CookieAtlasGraphicsFormat cookieFormat; //Field offset: 0x4
	public int cookieAtlasLastValidMip; //Field offset: 0x8
	[Obsolete("There is no more texture array for cookies, use cookie atlases properties instead.", False)]
	[SerializeField]
	internal int cookieTexArraySize; //Field offset: 0xC
	[FormerlySerializedAs("planarReflectionTextureSize")]
	[Obsolete("There is no more planar reflection atlas, use reflection probe atlases instead.", False)]
	[SerializeField]
	public PlanarReflectionAtlasResolution planarReflectionAtlasSize; //Field offset: 0x10
	[Obsolete("There is no more texture array for cube reflection probes, use reflection probe atlases properties instead.", False)]
	[SerializeField]
	internal int reflectionProbeCacheSize; //Field offset: 0x14
	[Obsolete("There is no more cube reflection probe size, use cube reflection probe size tiers instead.", False)]
	[SerializeField]
	internal CubeReflectionResolution reflectionCubemapSize; //Field offset: 0x18
	[Obsolete("There is no more max env light on screen, use max planar and cube reflection probes on screen instead.", False)]
	[SerializeField]
	internal int maxEnvLightsOnScreen; //Field offset: 0x1C
	public bool reflectionCacheCompressed; //Field offset: 0x20
	public ReflectionAndPlanarProbeFormat reflectionProbeFormat; //Field offset: 0x24
	public ReflectionProbeTextureCacheResolution reflectionProbeTexCacheSize; //Field offset: 0x28
	public int reflectionProbeTexLastValidCubeMip; //Field offset: 0x2C
	public int reflectionProbeTexLastValidPlanarMip; //Field offset: 0x30
	public bool reflectionProbeDecreaseResToFit; //Field offset: 0x34
	public SkyResolution skyReflectionSize; //Field offset: 0x38
	public LayerMask skyLightingOverrideLayerMask; //Field offset: 0x3C
	public bool supportFabricConvolution; //Field offset: 0x40
	public int maxDirectionalLightsOnScreen; //Field offset: 0x44
	public int maxPunctualLightsOnScreen; //Field offset: 0x48
	public int maxAreaLightsOnScreen; //Field offset: 0x4C
	public int maxCubeReflectionOnScreen; //Field offset: 0x50
	public int maxPlanarReflectionOnScreen; //Field offset: 0x54
	public int maxDecalsOnScreen; //Field offset: 0x58
	public int maxLightsPerClusterCell; //Field offset: 0x5C
	[Obsolete("The texture resolution limit in volumetric fogs have been removed. This field is unused.")]
	public LocalVolumetricFogResolution maxLocalVolumetricFogSize; //Field offset: 0x60
	[Range(1, 1024)]
	public int maxLocalVolumetricFogOnScreen; //Field offset: 0x64

	private static GlobalLightLoopSettings() { }

	internal static Vector2Int GetReflectionProbeTextureCacheDim(ReflectionProbeTextureCacheResolution resolution) { }

	internal static GlobalLightLoopSettings NewDefault() { }

}

