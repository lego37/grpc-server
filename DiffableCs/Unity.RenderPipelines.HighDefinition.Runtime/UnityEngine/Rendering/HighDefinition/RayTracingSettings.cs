namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Ray Tracing/Ray Tracing Settings (Preview)", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class RayTracingSettings : VolumeComponent
{
	[Tooltip("Controls the bias for all real-time ray tracing effects.")]
	public ClampedFloatParameter rayBias; //Field offset: 0x38
	[Tooltip("Controls the Ray Bias value used when the distance between the pixel and the camera is close to the far plane. Between the near and far plane the Ray Bias and Distant Ray Bias are interpolated linearly. This does not affect Path Tracing or Recursive Rendering. This value can be increased to mitigate Ray Tracing z-fighting issues at a distance.")]
	public ClampedFloatParameter distantRayBias; //Field offset: 0x40
	[FormerlySerializedAs("extendCulling")]
	[Tooltip("When enabled, the culling region for punctual and area lights shadow maps is increased from frustum culling to extended culling. For Directional lights, cascades are not extended, but additional objects may appear in the cascades.")]
	public BoolParameter extendShadowCulling; //Field offset: 0x48
	[Tooltip("Enables the override of the camera culling. This increases the validity area of animated skinned mesh that are outside of the frustum.")]
	public BoolParameter extendCameraCulling; //Field offset: 0x50
	[Tooltip("Controls the maximal ray length for ray traced directional shadows.")]
	public MinFloatParameter directionalShadowRayLength; //Field offset: 0x58
	[Tooltip("Controls the fallback directional shadow value that is used when the point to shade is outside of the cascade.")]
	public ClampedFloatParameter directionalShadowFallbackIntensity; //Field offset: 0x60
	[AdditionalProperty]
	[Tooltip("Controls how the ray tracing acceleration structure is build.")]
	public RTASBuildModeParameter buildMode; //Field offset: 0x68
	[AdditionalProperty]
	[Tooltip("Controls how the maximum distance for the ray tracing culling is defined.")]
	public RTASCullingModeParameter cullingMode; //Field offset: 0x70
	[Tooltip("Specifies the radius of the sphere used to cull objects out of the ray tracing acceleration structure when the culling mode is set to Sphere.")]
	public MinFloatParameter cullingDistance; //Field offset: 0x78

	public RayTracingSettings() { }

}

