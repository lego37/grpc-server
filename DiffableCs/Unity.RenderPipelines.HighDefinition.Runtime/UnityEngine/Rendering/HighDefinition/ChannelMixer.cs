namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Post-processing/Channel Mixer", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class ChannelMixer : VolumeComponent, IPostProcessComponent
{
	[Header("Red Output Channel")]
	[InspectorName("Red")]
	[Tooltip("Controls the influence of the red channel in the output red channel.")]
	public ClampedFloatParameter redOutRedIn; //Field offset: 0x38
	[InspectorName("Green")]
	[Tooltip("Controls the influence of the green channel in the output red channel.")]
	public ClampedFloatParameter redOutGreenIn; //Field offset: 0x40
	[InspectorName("Blue")]
	[Tooltip("Controls the influence of the blue channel in the output red channel.")]
	public ClampedFloatParameter redOutBlueIn; //Field offset: 0x48
	[Header("Green Output Channel")]
	[InspectorName("Red")]
	[Tooltip("Controls the influence of the red channel in the output green channel.")]
	public ClampedFloatParameter greenOutRedIn; //Field offset: 0x50
	[InspectorName("Green")]
	[Tooltip("Controls the influence of the green channel in the output green channel.")]
	public ClampedFloatParameter greenOutGreenIn; //Field offset: 0x58
	[InspectorName("Blue")]
	[Tooltip("Controls the influence of the blue channel in the output green channel.")]
	public ClampedFloatParameter greenOutBlueIn; //Field offset: 0x60
	[Header("Blue Output Channel")]
	[InspectorName("Red")]
	[Tooltip("Controls the influence of the red channel in the output blue channel.")]
	public ClampedFloatParameter blueOutRedIn; //Field offset: 0x68
	[InspectorName("Green")]
	[Tooltip("Controls the influence of the green channel in the output blue channel.")]
	public ClampedFloatParameter blueOutGreenIn; //Field offset: 0x70
	[InspectorName("Blue")]
	[Tooltip("Controls the influence of the blue channel in the output blue channel.")]
	public ClampedFloatParameter blueOutBlueIn; //Field offset: 0x78

	public ChannelMixer() { }

	public override bool IsActive() { }

}

