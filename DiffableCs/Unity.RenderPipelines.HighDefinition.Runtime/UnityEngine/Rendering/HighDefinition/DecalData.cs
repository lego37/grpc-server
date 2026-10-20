namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), False, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Decal\\Decal.cs")]
internal struct DecalData
{
	public Matrix4x4 worldToDecal; //Field offset: 0x0
	public Matrix4x4 normalToWorld; //Field offset: 0x40
	public Vector4 diffuseScaleBias; //Field offset: 0x80
	public Vector4 normalScaleBias; //Field offset: 0x90
	public Vector4 maskScaleBias; //Field offset: 0xA0
	public Vector4 baseColor; //Field offset: 0xB0
	public Vector4 remappingAOS; //Field offset: 0xC0
	public Vector4 scalingBAndRemappingM; //Field offset: 0xD0
	public Vector3 blendParams; //Field offset: 0xE0
	public uint decalLayerMask; //Field offset: 0xEC

}

