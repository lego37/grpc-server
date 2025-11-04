namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Ray Tracing/SubSurface Scattering (Preview)", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class SubSurfaceScattering : VolumeComponent
{
	[Tooltip("Enable ray traced sub-surface scattering.")]
	public BoolParameter rayTracing; //Field offset: 0x38
	[Tooltip("Number of samples for sub-surface scattering.")]
	public ClampedIntParameter sampleCount; //Field offset: 0x40

	public SubSurfaceScattering() { }

}

