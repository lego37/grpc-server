namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Shadowing/Micro Shadows", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public class MicroShadowing : VolumeComponent
{
	[DisplayInfo(name = "State")]
	[Tooltip("Enables micro shadows for directional lights.")]
	public BoolParameter enable; //Field offset: 0x38
	[Tooltip("Controls the opacity of the micro shadows.")]
	public ClampedFloatParameter opacity; //Field offset: 0x40

	private MicroShadowing() { }

}

