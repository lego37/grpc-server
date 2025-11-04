namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), False, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Water\\WaterSystemDef.cs")]
internal struct WaterSurfaceProfile
{
	public Vector3 waterAmbientProbe; //Field offset: 0x0
	public float tipScatteringHeight; //Field offset: 0xC
	public float bodyScatteringHeight; //Field offset: 0x10
	public float maxRefractionDistance; //Field offset: 0x14
	public uint lightLayers; //Field offset: 0x18
	public int cameraUnderWater; //Field offset: 0x1C
	public Vector3 transparencyColor; //Field offset: 0x20
	public float outScatteringCoefficient; //Field offset: 0x2C
	public Vector3 scatteringColor; //Field offset: 0x30
	public float envPerceptualRoughness; //Field offset: 0x3C
	public float smoothnessFadeStart; //Field offset: 0x40
	public float smoothnessFadeDistance; //Field offset: 0x44
	public float roughnessEndValue; //Field offset: 0x48
	public float padding; //Field offset: 0x4C

}

