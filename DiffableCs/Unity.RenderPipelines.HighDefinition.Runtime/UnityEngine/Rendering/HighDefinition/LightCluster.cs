namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Ray Tracing/Light Cluster (Preview)", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class LightCluster : VolumeComponent
{
	[Tooltip("Controls the range of the cluster around the camera in meters.")]
	public MinFloatParameter cameraClusterRange; //Field offset: 0x38

	public LightCluster() { }

}

