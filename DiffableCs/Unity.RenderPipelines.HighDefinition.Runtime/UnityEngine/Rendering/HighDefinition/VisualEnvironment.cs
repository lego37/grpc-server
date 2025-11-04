namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Visual Environment", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class VisualEnvironment : VolumeComponent
{
	[Header("Sky")]
	public NoInterpIntParameter skyType; //Field offset: 0x38
	public NoInterpIntParameter cloudType; //Field offset: 0x40
	public SkyAmbientModeParameter skyAmbientMode; //Field offset: 0x48
	[Header("Wind")]
	public ClampedFloatParameter windOrientation; //Field offset: 0x50
	public FloatParameter windSpeed; //Field offset: 0x58
	[SerializeField]
	internal FogTypeParameter fogType; //Field offset: 0x60

	public VisualEnvironment() { }

}

