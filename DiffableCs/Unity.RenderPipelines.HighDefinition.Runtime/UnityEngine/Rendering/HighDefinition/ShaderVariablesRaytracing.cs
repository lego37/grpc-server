namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\RenderPipeline\\Raytracing\\Shaders\\ShaderVariablesRaytracing.cs", needAccessors = False, generateCBuffer = True, constantRegister = 3)]
internal struct ShaderVariablesRaytracing
{
	public float _RayTracingPadding0; //Field offset: 0x0
	public float _RaytracingRayMaxLength; //Field offset: 0x4
	public int _RaytracingNumSamples; //Field offset: 0x8
	public int _RaytracingSampleIndex; //Field offset: 0xC
	public float _RaytracingIntensityClamp; //Field offset: 0x10
	public int _RayCountEnabled; //Field offset: 0x14
	public int _RaytracingPreExposition; //Field offset: 0x18
	public float _RaytracingCameraNearPlane; //Field offset: 0x1C
	public float _RaytracingPixelSpreadAngle; //Field offset: 0x20
	public float _RaytracingReflectionMinSmoothness; //Field offset: 0x24
	public float _RaytracingReflectionSmoothnessFadeStart; //Field offset: 0x28
	public int _RaytracingMinRecursion; //Field offset: 0x2C
	public int _RaytracingMaxRecursion; //Field offset: 0x30
	public int _RayTracingDiffuseLightingOnly; //Field offset: 0x34
	public float _DirectionalShadowFallbackIntensity; //Field offset: 0x38
	public float _RayTracingLodBias; //Field offset: 0x3C
	public int _RayTracingRayMissFallbackHierarchy; //Field offset: 0x40
	public int _RayTracingLastBounceFallbackHierarchy; //Field offset: 0x44
	public int _RayTracingClampingFlag; //Field offset: 0x48
	public float _RayTracingAmbientProbeDimmer; //Field offset: 0x4C
	public int _RayTracingAPVRayMiss; //Field offset: 0x50
	public float _RayTracingRayBias; //Field offset: 0x54
	public float _RayTracingDistantRayBias; //Field offset: 0x58
	public int _PaddingRT0; //Field offset: 0x5C

}

