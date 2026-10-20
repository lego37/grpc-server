namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Lighting\\VolumetricLighting\\HDRenderPipeline.VolumetricLighting.cs")]
internal struct LocalVolumetricFogEngineData
{
	public Vector3 scattering; //Field offset: 0x0
	public float extinction; //Field offset: 0xC
	public Vector3 textureTiling; //Field offset: 0x10
	public int invertFade; //Field offset: 0x1C
	public Vector3 textureScroll; //Field offset: 0x20
	public float rcpDistFadeLen; //Field offset: 0x2C
	public Vector3 rcpPosFaceFade; //Field offset: 0x30
	public float endTimesRcpDistFadeLen; //Field offset: 0x3C
	public Vector3 rcpNegFaceFade; //Field offset: 0x40
	public LocalVolumetricFogBlendingMode blendingMode; //Field offset: 0x4C
	public Vector3 albedo; //Field offset: 0x50
	public LocalVolumetricFogFalloffMode falloffMode; //Field offset: 0x5C

	public static LocalVolumetricFogEngineData GetNeutralValues() { }

}

