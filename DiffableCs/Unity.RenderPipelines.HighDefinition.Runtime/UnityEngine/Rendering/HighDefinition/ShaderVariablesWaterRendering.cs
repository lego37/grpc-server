namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Water\\WaterSystemDef.cs", needAccessors = False, generateCBuffer = True)]
internal struct ShaderVariablesWaterRendering
{
	public Vector2 _GridSize; //Field offset: 0x0
	public Vector2 _WaterRotation; //Field offset: 0x8
	public Vector4 _PatchOffset; //Field offset: 0x10
	public uint _WaterLODCount; //Field offset: 0x20
	public uint _NumWaterPatches; //Field offset: 0x24
	public float _FoamIntensity; //Field offset: 0x28
	public float _CausticsIntensity; //Field offset: 0x2C
	public Vector2 _WaterMaskScale; //Field offset: 0x30
	public Vector2 _WaterMaskOffset; //Field offset: 0x38
	public Vector2 _FoamMaskScale; //Field offset: 0x40
	public Vector2 _FoamMaskOffset; //Field offset: 0x48
	public float _CausticsPlaneBlendDistance; //Field offset: 0x50
	public int _WaterCausticsEnabled; //Field offset: 0x54
	public uint _WaterDecalLayer; //Field offset: 0x58
	public int _InfiniteSurface; //Field offset: 0x5C
	public float _WaterMaxTessellationFactor; //Field offset: 0x60
	public float _WaterTessellationFadeStart; //Field offset: 0x64
	public float _WaterTessellationFadeRange; //Field offset: 0x68
	public int _CameraInUnderwaterRegion; //Field offset: 0x6C

}

