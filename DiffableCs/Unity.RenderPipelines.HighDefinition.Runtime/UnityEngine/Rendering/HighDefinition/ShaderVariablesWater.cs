namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Water\\WaterSystemDef.cs", needAccessors = False, generateCBuffer = True)]
internal struct ShaderVariablesWater
{
	public uint _BandResolution; //Field offset: 0x0
	public float _MaxWaveHeight; //Field offset: 0x4
	public float _SimulationTime; //Field offset: 0x8
	public float _ScatteringWaveHeight; //Field offset: 0xC
	public Vector4 _PatchSize; //Field offset: 0x10
	public Vector4 _PatchAmplitudeMultiplier; //Field offset: 0x20
	public Vector4 _PatchDirectionDampener; //Field offset: 0x30
	public Vector4 _PatchWindSpeed; //Field offset: 0x40
	public Vector4 _PatchWindOrientation; //Field offset: 0x50
	public Vector4 _PatchCurrentSpeed; //Field offset: 0x60
	public Vector4 _PatchCurrentOrientation; //Field offset: 0x70
	public Vector4 _PatchFadeStart; //Field offset: 0x80
	public Vector4 _PatchFadeDistance; //Field offset: 0x90
	public Vector4 _PatchFadeValue; //Field offset: 0xA0
	public float _SimulationFoamSmoothness; //Field offset: 0xB0
	public float _JacobianDrag; //Field offset: 0xB4
	public float _SimulationFoamAmount; //Field offset: 0xB8
	public float _SSSMaskCoefficient; //Field offset: 0xBC
	public float _Choppiness; //Field offset: 0xC0
	public float _DeltaTime; //Field offset: 0xC4
	public float _MaxWaveDisplacement; //Field offset: 0xC8
	public float _MaxRefractionDistance; //Field offset: 0xCC
	public Vector2 _FoamOffsets; //Field offset: 0xD0
	public float _FoamTilling; //Field offset: 0xD8
	public float _WindFoamAttenuation; //Field offset: 0xDC
	public Vector4 _TransparencyColor; //Field offset: 0xE0
	public Vector4 _ScatteringColorTips; //Field offset: 0xF0
	public float _DisplacementScattering; //Field offset: 0x100
	public int _WaterInitialFrame; //Field offset: 0x104
	public int _SurfaceIndex; //Field offset: 0x108
	public float _CausticsRegionSize; //Field offset: 0x10C
	public Vector4 _ScatteringLambertLighting; //Field offset: 0x110
	public Vector4 _DeepFoamColor; //Field offset: 0x120
	public float _OutScatteringCoefficient; //Field offset: 0x130
	public float _FoamSmoothness; //Field offset: 0x134
	public float _HeightBasedScattering; //Field offset: 0x138
	public float _WaterSmoothness; //Field offset: 0x13C
	public Vector4 _FoamJacobianLambda; //Field offset: 0x140
	public int _WaterRefSimRes; //Field offset: 0x150
	public float _WaterSpectrumOffset; //Field offset: 0x154
	public int _WaterSampleOffset; //Field offset: 0x158
	public int _WaterBandCount; //Field offset: 0x15C
	public Vector2 _PaddingW0; //Field offset: 0x160
	public float _AmbientScattering; //Field offset: 0x168
	public int _CausticsBandIndex; //Field offset: 0x16C

}

