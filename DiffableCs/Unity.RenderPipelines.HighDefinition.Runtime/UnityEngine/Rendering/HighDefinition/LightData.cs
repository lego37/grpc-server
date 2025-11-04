namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), False, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Lighting\\LightDefinition.cs")]
internal struct LightData
{
	public Vector3 positionRWS; //Field offset: 0x0
	public uint lightLayers; //Field offset: 0xC
	public float lightDimmer; //Field offset: 0x10
	public float volumetricLightDimmer; //Field offset: 0x14
	[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
	public float angleScale; //Field offset: 0x18
	[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
	public float angleOffset; //Field offset: 0x1C
	public Vector3 forward; //Field offset: 0x20
	public float iesCut; //Field offset: 0x2C
	public GPULightType lightType; //Field offset: 0x30
	public Vector3 right; //Field offset: 0x34
	public float penumbraTint; //Field offset: 0x40
	[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
	public float range; //Field offset: 0x44
	public CookieMode cookieMode; //Field offset: 0x48
	public int shadowIndex; //Field offset: 0x4C
	public Vector3 up; //Field offset: 0x50
	public float rangeAttenuationScale; //Field offset: 0x5C
	public Vector3 color; //Field offset: 0x60
	public float rangeAttenuationBias; //Field offset: 0x6C
	public Vector4 cookieScaleOffset; //Field offset: 0x70
	public Vector3 shadowTint; //Field offset: 0x80
	public float shadowDimmer; //Field offset: 0x8C
	public float volumetricShadowDimmer; //Field offset: 0x90
	public int nonLightMappedOnly; //Field offset: 0x94
	[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
	public float minRoughness; //Field offset: 0x98
	public int screenSpaceShadowIndex; //Field offset: 0x9C
	[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
	public Vector4 shadowMaskSelector; //Field offset: 0xA0
	[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
	public Vector4 size; //Field offset: 0xB0
	public int contactShadowMask; //Field offset: 0xC0
	public float diffuseDimmer; //Field offset: 0xC4
	public float specularDimmer; //Field offset: 0xC8
	public float __unused__; //Field offset: 0xCC
	public Vector2 padding; //Field offset: 0xD0
	public float isRayTracedContactShadow; //Field offset: 0xD8
	public float boxLightSafeExtent; //Field offset: 0xDC

}

