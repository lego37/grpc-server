namespace UnityEngine.Rendering.HighDefinition;

[Obsolete]
internal class VolumetricFog : AtmosphericScattering
{
	public ColorParameter albedo; //Field offset: 0x78
	public MinFloatParameter meanFreePath; //Field offset: 0x80
	public FloatParameter baseHeight; //Field offset: 0x88
	public FloatParameter maximumHeight; //Field offset: 0x90
	public ClampedFloatParameter anisotropy; //Field offset: 0x98
	public ClampedFloatParameter globalLightProbeDimmer; //Field offset: 0xA0
	public BoolParameter enableDistantFog; //Field offset: 0xA8

	private VolumetricFog() { }

	internal virtual void PushShaderParameters(HDCamera hdCamera, CommandBuffer cmd) { }

}

