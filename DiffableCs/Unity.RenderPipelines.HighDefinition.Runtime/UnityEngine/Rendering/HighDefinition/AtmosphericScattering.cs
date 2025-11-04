namespace UnityEngine.Rendering.HighDefinition;

internal abstract class AtmosphericScattering : VolumeComponent
{
	public FogColorParameter colorMode; //Field offset: 0x38
	[Tooltip("Specifies the constant color of the fog.")]
	public ColorParameter color; //Field offset: 0x40
	[Tooltip("Specifies the tint of the fog.")]
	public ColorParameter tint; //Field offset: 0x48
	[Tooltip("Controls the overall density of the fog. Acts as a global multiplier.")]
	public ClampedFloatParameter density; //Field offset: 0x50
	[Tooltip("Sets the maximum fog distance HDRP uses when it shades the skybox or the Far Clipping Plane of the Camera.")]
	public MinFloatParameter maxFogDistance; //Field offset: 0x58
	[Tooltip("Controls the maximum mip map HDRP uses for mip fog (0 is the lowest mip and 1 is the highest mip).")]
	public ClampedFloatParameter mipFogMaxMip; //Field offset: 0x60
	[Tooltip("Sets the distance at which HDRP uses the minimum mip image of the blurred sky texture as the fog color.")]
	public MinFloatParameter mipFogNear; //Field offset: 0x68
	[Tooltip("Sets the distance at which HDRP uses the maximum mip image of the blurred sky texture as the fog color.")]
	public MinFloatParameter mipFogFar; //Field offset: 0x70

	protected AtmosphericScattering() { }

	internal abstract void PushShaderParameters(HDCamera hdCamera, CommandBuffer cmd) { }

}

