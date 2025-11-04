namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\RenderPipeline\\Raytracing\\Shaders\\ShaderVariablesRaytracingLightLoop.cs", needAccessors = False, generateCBuffer = True, constantRegister = 4)]
internal struct ShaderVariablesRaytracingLightLoop
{
	public Vector3 _MinClusterPos; //Field offset: 0x0
	public uint _LightPerCellCount; //Field offset: 0xC
	public Vector3 _MaxClusterPos; //Field offset: 0x10
	public uint _PunctualLightCountRT; //Field offset: 0x1C
	public uint _AreaLightCountRT; //Field offset: 0x20
	public uint _EnvLightCountRT; //Field offset: 0x24

}

