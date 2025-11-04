namespace UnityEngine.Rendering.HighDefinition;

[Obsolete]
internal class VolumetricLightingController : VolumeComponent
{
	[Tooltip("Sets the distance (in meters) from the Camera's Near Clipping Plane to the back of the Camera's volumetric lighting buffer.")]
	public MinFloatParameter depthExtent; //Field offset: 0x38
	[FormerlySerializedAs("depthDistributionUniformity")]
	[Tooltip("Controls the distribution of slices along the Camera's focal axis. 0 is exponential distribution and 1 is linear distribution.")]
	public ClampedFloatParameter sliceDistributionUniformity; //Field offset: 0x40

	private VolumetricLightingController() { }

}

