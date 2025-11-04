namespace UnityEngine.Rendering.HighDefinition;

internal struct HDLightRenderData
{
	public PointLightHDType pointLightType; //Field offset: 0x0
	public SpotLightShape spotLightShape; //Field offset: 0x4
	public AreaLightShape areaLightShape; //Field offset: 0x8
	public LightLayerEnum lightLayer; //Field offset: 0xC
	public float fadeDistance; //Field offset: 0x10
	public float distance; //Field offset: 0x14
	public float angularDiameter; //Field offset: 0x18
	public float volumetricFadeDistance; //Field offset: 0x1C
	public bool includeForRayTracing; //Field offset: 0x20
	public bool useScreenSpaceShadows; //Field offset: 0x21
	public bool useRayTracedShadows; //Field offset: 0x22
	public bool colorShadow; //Field offset: 0x23
	public float lightDimmer; //Field offset: 0x24
	public float volumetricDimmer; //Field offset: 0x28
	public float shadowDimmer; //Field offset: 0x2C
	public float shadowFadeDistance; //Field offset: 0x30
	public float volumetricShadowDimmer; //Field offset: 0x34
	public float shapeWidth; //Field offset: 0x38
	public float shapeHeight; //Field offset: 0x3C
	public float aspectRatio; //Field offset: 0x40
	public float innerSpotPercent; //Field offset: 0x44
	public float spotIESCutoffPercent; //Field offset: 0x48
	public float shapeRadius; //Field offset: 0x4C
	public float barnDoorLength; //Field offset: 0x50
	public float barnDoorAngle; //Field offset: 0x54
	public float flareSize; //Field offset: 0x58
	public float flareFalloff; //Field offset: 0x5C
	public bool affectVolumetric; //Field offset: 0x60
	public bool affectDiffuse; //Field offset: 0x61
	public bool affectSpecular; //Field offset: 0x62
	public bool applyRangeAttenuation; //Field offset: 0x63
	public bool penumbraTint; //Field offset: 0x64
	public bool interactsWithSky; //Field offset: 0x65
	public Color surfaceTint; //Field offset: 0x68
	public Color shadowTint; //Field offset: 0x78
	public Color flareTint; //Field offset: 0x88

}

