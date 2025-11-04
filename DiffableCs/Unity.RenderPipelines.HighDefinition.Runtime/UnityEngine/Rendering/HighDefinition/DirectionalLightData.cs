namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), False, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Lighting\\LightDefinition.cs")]
internal struct DirectionalLightData
{
	public Vector3 positionRWS; //Field offset: 0x0
	public uint lightLayers; //Field offset: 0xC
	public float lightDimmer; //Field offset: 0x10
	public float volumetricLightDimmer; //Field offset: 0x14
	public Vector3 forward; //Field offset: 0x18
	public CookieMode cookieMode; //Field offset: 0x24
	public Vector4 cookieScaleOffset; //Field offset: 0x28
	public Vector3 right; //Field offset: 0x38
	public int shadowIndex; //Field offset: 0x44
	public Vector3 up; //Field offset: 0x48
	public int contactShadowIndex; //Field offset: 0x54
	public Vector3 color; //Field offset: 0x58
	public int contactShadowMask; //Field offset: 0x64
	public Vector3 shadowTint; //Field offset: 0x68
	public float shadowDimmer; //Field offset: 0x74
	public float volumetricShadowDimmer; //Field offset: 0x78
	public int nonLightMappedOnly; //Field offset: 0x7C
	[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
	public float minRoughness; //Field offset: 0x80
	public int screenSpaceShadowIndex; //Field offset: 0x84
	[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
	public Vector4 shadowMaskSelector; //Field offset: 0x88
	public float diffuseDimmer; //Field offset: 0x98
	public float specularDimmer; //Field offset: 0x9C
	public float penumbraTint; //Field offset: 0xA0
	public float isRayTracedContactShadow; //Field offset: 0xA4
	public float distanceFromCamera; //Field offset: 0xA8
	public float angularDiameter; //Field offset: 0xAC
	public float flareFalloff; //Field offset: 0xB0
	public float flareCosInner; //Field offset: 0xB4
	public float flareCosOuter; //Field offset: 0xB8
	public float __unused__; //Field offset: 0xBC
	public Vector3 flareTint; //Field offset: 0xC0
	public float flareSize; //Field offset: 0xCC
	public Vector3 surfaceTint; //Field offset: 0xD0
	public Vector4 surfaceTextureScaleOffset; //Field offset: 0xDC

}

