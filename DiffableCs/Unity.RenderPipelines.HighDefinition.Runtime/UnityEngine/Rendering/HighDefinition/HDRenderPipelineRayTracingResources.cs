namespace UnityEngine.Rendering.HighDefinition;

internal class HDRenderPipelineRayTracingResources : HDRenderPipelineResources
{
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/Reflections/RaytracingReflections.raytrace", Package::Root (1))]
	public RayTracingShader reflectionRaytracingRT; //Field offset: 0x18
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/Reflections/RaytracingReflections.compute", Package::Root (1))]
	public ComputeShader reflectionRaytracingCS; //Field offset: 0x20
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/RaytracingReflectionFilter.compute", Package::Root (1))]
	public ComputeShader reflectionBilateralFilterCS; //Field offset: 0x28
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/Shadows/RaytracingShadow.raytrace", Package::Root (1))]
	public RayTracingShader shadowRaytracingRT; //Field offset: 0x30
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/Shadows/RayTracingContactShadow.raytrace", Package::Root (1))]
	public RayTracingShader contactShadowRayTracingRT; //Field offset: 0x38
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/Shadows/RaytracingShadow.compute", Package::Root (1))]
	public ComputeShader shadowRaytracingCS; //Field offset: 0x40
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/Shadows/RaytracingShadowFilter.compute", Package::Root (1))]
	public ComputeShader shadowFilterCS; //Field offset: 0x48
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/RaytracingRenderer.raytrace", Package::Root (1))]
	public RayTracingShader forwardRaytracing; //Field offset: 0x50
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/RaytracingLightCluster.compute", Package::Root (1))]
	public ComputeShader lightClusterBuildCS; //Field offset: 0x58
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/DebugLightCluster.shader", Package::Root (1))]
	public Shader lightClusterDebugS; //Field offset: 0x60
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/DebugLightCluster.compute", Package::Root (1))]
	public ComputeShader lightClusterDebugCS; //Field offset: 0x68
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/IndirectDiffuse/RaytracingIndirectDiffuse_APVOff.raytrace", Package::Root (1))]
	public RayTracingShader indirectDiffuseRaytracingOffRT; //Field offset: 0x70
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/IndirectDiffuse/RaytracingIndirectDiffuse_APVL1.raytrace", Package::Root (1))]
	public RayTracingShader indirectDiffuseRaytracingL1RT; //Field offset: 0x78
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/IndirectDiffuse/RaytracingIndirectDiffuse_APVL2.raytrace", Package::Root (1))]
	public RayTracingShader indirectDiffuseRaytracingL2RT; //Field offset: 0x80
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/IndirectDiffuse/RaytracingIndirectDiffuse.compute", Package::Root (1))]
	public ComputeShader indirectDiffuseRaytracingCS; //Field offset: 0x88
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/RaytracingAmbientOcclusion.raytrace", Package::Root (1))]
	public RayTracingShader aoRaytracingRT; //Field offset: 0x90
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/RaytracingAmbientOcclusion.compute", Package::Root (1))]
	public ComputeShader aoRaytracingCS; //Field offset: 0x98
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/RayTracingSubSurface.raytrace", Package::Root (1))]
	public RayTracingShader subSurfaceRayTracingRT; //Field offset: 0xA0
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/SubSurface/RayTracingSubSurface.compute", Package::Root (1))]
	public ComputeShader subSurfaceRayTracingCS; //Field offset: 0xA8
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/Denoising/SimpleDenoiser.compute", Package::Root (1))]
	public ComputeShader simpleDenoiserCS; //Field offset: 0xB0
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/Denoising/ReflectionDenoiser.compute", Package::Root (1))]
	public ComputeShader reflectionDenoiserCS; //Field offset: 0xB8
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/Denoising/DiffuseShadowDenoiser.compute", Package::Root (1))]
	public ComputeShader diffuseShadowDenoiserCS; //Field offset: 0xC0
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/Deferred/RaytracingGBuffer.raytrace", Package::Root (1))]
	public RayTracingShader gBufferRaytracingRT; //Field offset: 0xC8
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/Deferred/RaytracingDeferred.compute", Package::Root (1))]
	public ComputeShader deferredRaytracingCS; //Field offset: 0xD0
	[Reload("Runtime/RenderPipeline/PathTracing/Shaders/PathTracingMain.raytrace", Package::Root (1))]
	public RayTracingShader pathTracingRT; //Field offset: 0xD8
	[Reload("Runtime/RenderPipeline/PathTracing/Shaders/PathTracingSkySamplingData.compute", Package::Root (1))]
	public ComputeShader pathTracingSkySamplingDataCS; //Field offset: 0xE0
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/RayMarching.compute", Package::Root (1))]
	public ComputeShader rayMarchingCS; //Field offset: 0xE8
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/Common/RayBinning.compute", Package::Root (1))]
	public ComputeShader rayBinningCS; //Field offset: 0xF0
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/CountTracedRays.compute", Package::Root (1))]
	public ComputeShader countTracedRays; //Field offset: 0xF8
	[Reload("Runtime/RenderPipelineResources/Texture/ReflectionKernelMapping.png", Package::Root (1))]
	public Texture2D reflectionFilterMapping; //Field offset: 0x100
	[Reload("Runtime/RenderPipeline/Raytracing/Shaders/RTASDebug.raytrace", Package::Root (1))]
	public RayTracingShader rtasDebug; //Field offset: 0x108

	public HDRenderPipelineRayTracingResources() { }

}

