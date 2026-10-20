namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Lighting\\VolumetricLighting\\VolumetricCloudsDef.cs", needAccessors = False, generateCBuffer = True)]
internal struct ShaderVariablesClouds
{
	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_DistanceBasedWeights>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	public float _MaxRayMarchingDistance; //Field offset: 0x0
	public float _HighestCloudAltitude; //Field offset: 0x4
	public float _LowestCloudAltitude; //Field offset: 0x8
	public float _EarthRadius; //Field offset: 0xC
	public Vector2 _CloudRangeSquared; //Field offset: 0x10
	public int _NumPrimarySteps; //Field offset: 0x18
	public int _NumLightSteps; //Field offset: 0x1C
	public Vector4 _CloudMapTiling; //Field offset: 0x20
	public Vector2 _WindDirection; //Field offset: 0x30
	public Vector2 _WindVector; //Field offset: 0x38
	public Vector2 _ShapeNoiseOffset; //Field offset: 0x40
	public float _VerticalShapeWindDisplacement; //Field offset: 0x48
	public float _VerticalErosionWindDisplacement; //Field offset: 0x4C
	public float _VerticalShapeNoiseOffset; //Field offset: 0x50
	public float _LargeWindSpeed; //Field offset: 0x54
	public float _MediumWindSpeed; //Field offset: 0x58
	public float _SmallWindSpeed; //Field offset: 0x5C
	public Vector4 _SunLightColor; //Field offset: 0x60
	public Vector4 _SunDirection; //Field offset: 0x70
	public int _PhysicallyBasedSun; //Field offset: 0x80
	public float _MultiScattering; //Field offset: 0x84
	public float _ErosionOcclusion; //Field offset: 0x88
	public float _PowderEffectIntensity; //Field offset: 0x8C
	public float _NormalizationFactor; //Field offset: 0x90
	public float _MaxCloudDistance; //Field offset: 0x94
	public float _DensityMultiplier; //Field offset: 0x98
	public float _ShapeFactor; //Field offset: 0x9C
	public float _ErosionFactor; //Field offset: 0xA0
	public float _ShapeScale; //Field offset: 0xA4
	public float _ErosionScale; //Field offset: 0xA8
	public float _TemporalAccumulationFactor; //Field offset: 0xAC
	public Vector4 _ScatteringTint; //Field offset: 0xB0
	public Vector4 _FinalScreenSize; //Field offset: 0xC0
	public Vector4 _IntermediateScreenSize; //Field offset: 0xD0
	public Vector4 _TraceScreenSize; //Field offset: 0xE0
	public Vector2 _HistoryViewportSize; //Field offset: 0xF0
	public Vector2 _HistoryBufferSize; //Field offset: 0xF8
	public int _ExposureSunColor; //Field offset: 0x100
	public int _AccumulationFrameIndex; //Field offset: 0x104
	public int _SubPixelIndex; //Field offset: 0x108
	public int _RenderForSky; //Field offset: 0x10C
	public float _FadeInStart; //Field offset: 0x110
	public float _FadeInDistance; //Field offset: 0x114
	public int _LowResolutionEvaluation; //Field offset: 0x118
	public int _EnableIntegration; //Field offset: 0x11C
	public Vector4 _SunRight; //Field offset: 0x120
	public Vector4 _SunUp; //Field offset: 0x130
	public float _ShadowIntensity; //Field offset: 0x140
	public float _ShadowFallbackValue; //Field offset: 0x144
	public int _ShadowCookieResolution; //Field offset: 0x148
	public float _ShadowPlaneOffset; //Field offset: 0x14C
	public Vector2 _ShadowRegionSize; //Field offset: 0x150
	public float _CloudHistoryInvalidation; //Field offset: 0x158
	public uint _IntermediateResolutionScale; //Field offset: 0x15C
	public Vector4 _WorldSpaceShadowCenter; //Field offset: 0x160
	public Matrix4x4 _CameraViewProjection_NO; //Field offset: 0x170
	public Matrix4x4 _CameraInverseViewProjection_NO; //Field offset: 0x1B0
	public Matrix4x4 _CameraPrevViewProjection_NO; //Field offset: 0x1F0
	public Matrix4x4 _CloudsPixelCoordToViewDirWS; //Field offset: 0x230
	public float _AltitudeDistortion; //Field offset: 0x270
	public float _ErosionFactorCompensation; //Field offset: 0x274
	public int _EnableFastToneMapping; //Field offset: 0x278
	public int _IsPlanarReflection; //Field offset: 0x27C
	public int _ValidMaxZMask; //Field offset: 0x280
	public float _ImprovedTransmittanceBlend; //Field offset: 0x284
	public float _CubicTransmittance; //Field offset: 0x288
	public int _Padding1; //Field offset: 0x28C
	[FixedBuffer(typeof(float, 48)]
	[HLSLArray(12, typeof(Vector4))]
	public <_DistanceBasedWeights>e__FixedBuffer _DistanceBasedWeights; //Field offset: 0x290

}

