namespace UnityEngine.Rendering.HighDefinition;

[Obsolete]
internal class ExponentialFog : AtmosphericScattering
{
	private static readonly int m_ExpFogParam; //Field offset: 0x0
	[Tooltip("Sets the distance from the Camera at which the fog reaches its maximum thickness.")]
	public MinFloatParameter fogDistance; //Field offset: 0x78
	[Tooltip("Sets the height, in world space, at which HDRP begins to decrease the fog density from 1.0.")]
	public FloatParameter fogBaseHeight; //Field offset: 0x80
	[Tooltip("Controls the falloff of height fog attenuation, larger values result in sharper attenuation.")]
	public ClampedFloatParameter fogHeightAttenuation; //Field offset: 0x88

	private static ExponentialFog() { }

	private ExponentialFog() { }

	internal virtual void PushShaderParameters(HDCamera hdCamera, CommandBuffer cmd) { }

}

