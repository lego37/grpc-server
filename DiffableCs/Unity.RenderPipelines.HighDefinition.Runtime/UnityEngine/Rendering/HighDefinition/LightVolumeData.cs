namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Lighting\\LightLoop\\LightLoop.cs")]
internal struct LightVolumeData
{
	public Vector3 lightPos; //Field offset: 0x0
	public uint lightVolume; //Field offset: 0xC
	public Vector3 lightAxisX; //Field offset: 0x10
	public uint lightCategory; //Field offset: 0x1C
	public Vector3 lightAxisY; //Field offset: 0x20
	public float radiusSq; //Field offset: 0x2C
	public Vector3 lightAxisZ; //Field offset: 0x30
	public float cotan; //Field offset: 0x3C
	public Vector3 boxInnerDist; //Field offset: 0x40
	public uint featureFlags; //Field offset: 0x4C
	public Vector3 boxInvRange; //Field offset: 0x50
	public float unused2; //Field offset: 0x5C

}

