namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Lighting\\VolumetricLighting\\HDRenderPipeline.VolumetricLighting.cs", needAccessors = False, generateCBuffer = True)]
internal struct VolumetricMaterialDataCBuffer
{
	public Vector4 _VolumetricMaterialObbRight; //Field offset: 0x0
	public Vector4 _VolumetricMaterialObbUp; //Field offset: 0x10
	public Vector4 _VolumetricMaterialObbExtents; //Field offset: 0x20
	public Vector4 _VolumetricMaterialObbCenter; //Field offset: 0x30
	public Vector4 _VolumetricMaterialAlbedo; //Field offset: 0x40
	public Vector4 _VolumetricMaterialRcpPosFaceFade; //Field offset: 0x50
	public Vector4 _VolumetricMaterialRcpNegFaceFade; //Field offset: 0x60
	public float _VolumetricMaterialInvertFade; //Field offset: 0x70
	public float _VolumetricMaterialExtinction; //Field offset: 0x74
	public float _VolumetricMaterialRcpDistFadeLen; //Field offset: 0x78
	public float _VolumetricMaterialEndTimesRcpDistFadeLen; //Field offset: 0x7C
	public float _VolumetricMaterialFalloffMode; //Field offset: 0x80
	public float padding0; //Field offset: 0x84
	public float padding1; //Field offset: 0x88
	public float padding2; //Field offset: 0x8C

}

