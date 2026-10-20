namespace UnityEngine.Rendering.HighDefinition;

public class LightingDebugSettings
{
	public DebugLightFilterMode debugLightFilterMode; //Field offset: 0x10
	public DebugLightingMode debugLightingMode; //Field offset: 0x14
	public bool debugLightLayers; //Field offset: 0x18
	public DebugLightLayersMask debugLightLayersFilterMask; //Field offset: 0x1C
	public bool debugSelectionLightLayers; //Field offset: 0x20
	public bool debugSelectionShadowLayers; //Field offset: 0x21
	public Vector4[] debugRenderingLayersColors; //Field offset: 0x28
	public ShadowMapDebugMode shadowDebugMode; //Field offset: 0x30
	public bool shadowDebugUseSelection; //Field offset: 0x34
	public uint shadowMapIndex; //Field offset: 0x38
	public float shadowMinValue; //Field offset: 0x3C
	public float shadowMaxValue; //Field offset: 0x40
	public float shadowResolutionScaleFactor; //Field offset: 0x44
	public bool clearShadowAtlas; //Field offset: 0x48
	public bool overrideSmoothness; //Field offset: 0x49
	public float overrideSmoothnessValue; //Field offset: 0x4C
	public bool overrideAlbedo; //Field offset: 0x50
	public Color overrideAlbedoValue; //Field offset: 0x54
	public bool overrideNormal; //Field offset: 0x64
	public bool overrideAmbientOcclusion; //Field offset: 0x65
	public float overrideAmbientOcclusionValue; //Field offset: 0x68
	public bool overrideSpecularColor; //Field offset: 0x6C
	public Color overrideSpecularColorValue; //Field offset: 0x70
	public bool overrideEmissiveColor; //Field offset: 0x80
	public Color overrideEmissiveColorValue; //Field offset: 0x84
	public bool displaySkyReflection; //Field offset: 0x94
	public float skyReflectionMipmap; //Field offset: 0x98
	public bool displayLightVolumes; //Field offset: 0x9C
	public LightVolumeDebug lightVolumeDebugByCategory; //Field offset: 0xA0
	public uint maxDebugLightCount; //Field offset: 0xA4
	public ExposureDebugMode exposureDebugMode; //Field offset: 0xA8
	public float debugExposure; //Field offset: 0xAC
	[Obsolete("Please use the lens attenuation mode in HDRP Global Settings", True)]
	public float debugLensAttenuation; //Field offset: 0xB0
	public bool showTonemapCurveAlongHistogramView; //Field offset: 0xB4
	public bool centerHistogramAroundMiddleGrey; //Field offset: 0xB5
	public bool displayFinalImageHistogramAsRGB; //Field offset: 0xB6
	public bool displayMaskOnly; //Field offset: 0xB7
	public bool displayOnSceneOverlay; //Field offset: 0xB8
	public HDRDebugMode hdrDebugMode; //Field offset: 0xBC
	public bool displayCookieAtlas; //Field offset: 0xC0
	public bool displayCookieCubeArray; //Field offset: 0xC1
	public uint cubeArraySliceIndex; //Field offset: 0xC4
	public uint cookieAtlasMipLevel; //Field offset: 0xC8
	public bool clearCookieAtlas; //Field offset: 0xCC
	public bool displayReflectionProbeAtlas; //Field offset: 0xCD
	public uint reflectionProbeMipLevel; //Field offset: 0xD0
	public uint reflectionProbeSlice; //Field offset: 0xD4
	public bool reflectionProbeApplyExposure; //Field offset: 0xD8
	public bool clearReflectionProbeAtlas; //Field offset: 0xD9
	public bool showPunctualLight; //Field offset: 0xDA
	public bool showDirectionalLight; //Field offset: 0xDB
	public bool showAreaLight; //Field offset: 0xDC
	public bool showReflectionProbe; //Field offset: 0xDD
	[Obsolete("The local volumetric fog atlas was removed. This field is unused.")]
	public bool displayLocalVolumetricFogAtlas; //Field offset: 0xDE
	public uint localVolumetricFogAtlasSlice; //Field offset: 0xE0
	public bool localVolumetricFogUseSelection; //Field offset: 0xE4
	public TileClusterDebug tileClusterDebug; //Field offset: 0xE8
	public TileClusterCategoryDebug tileClusterDebugByCategory; //Field offset: 0xEC
	public ClusterDebugMode clusterDebugMode; //Field offset: 0xF0
	public float clusterDebugDistance; //Field offset: 0xF4

	public LightingDebugSettings() { }

	internal static Vector4[] GetDefaultRenderingLayersColorPalette() { }

	public bool IsDebugDisplayEnabled() { }

	internal bool IsDebugDisplayRemovePostprocess() { }

}

