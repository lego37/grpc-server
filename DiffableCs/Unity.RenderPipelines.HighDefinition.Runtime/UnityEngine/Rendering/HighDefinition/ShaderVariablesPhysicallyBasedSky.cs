namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Sky\\PhysicallyBasedSky\\ShaderVariablesPhysicallyBasedSky.cs", needAccessors = False, generateCBuffer = True, constantRegister = 2)]
internal struct ShaderVariablesPhysicallyBasedSky
{
	public float _PlanetaryRadius; //Field offset: 0x0
	public float _RcpPlanetaryRadius; //Field offset: 0x4
	public float _AtmosphericDepth; //Field offset: 0x8
	public float _RcpAtmosphericDepth; //Field offset: 0xC
	public float _AtmosphericRadius; //Field offset: 0x10
	public float _AerosolAnisotropy; //Field offset: 0x14
	public float _AerosolPhasePartConstant; //Field offset: 0x18
	public float _Unused; //Field offset: 0x1C
	public float _AirDensityFalloff; //Field offset: 0x20
	public float _AirScaleHeight; //Field offset: 0x24
	public float _AerosolDensityFalloff; //Field offset: 0x28
	public float _AerosolScaleHeight; //Field offset: 0x2C
	public Vector4 _AirSeaLevelExtinction; //Field offset: 0x30
	public Vector4 _AirSeaLevelScattering; //Field offset: 0x40
	public Vector4 _AerosolSeaLevelScattering; //Field offset: 0x50
	public Vector4 _GroundAlbedo; //Field offset: 0x60
	public Vector4 _PlanetCenterPosition; //Field offset: 0x70
	public Vector4 _HorizonTint; //Field offset: 0x80
	public Vector4 _ZenithTint; //Field offset: 0x90
	public float _AerosolSeaLevelExtinction; //Field offset: 0xA0
	public float _IntensityMultiplier; //Field offset: 0xA4
	public float _ColorSaturation; //Field offset: 0xA8
	public float _AlphaSaturation; //Field offset: 0xAC
	public float _AlphaMultiplier; //Field offset: 0xB0
	public float _HorizonZenithShiftPower; //Field offset: 0xB4
	public float _HorizonZenithShiftScale; //Field offset: 0xB8
	public float _Unused2; //Field offset: 0xBC

}

