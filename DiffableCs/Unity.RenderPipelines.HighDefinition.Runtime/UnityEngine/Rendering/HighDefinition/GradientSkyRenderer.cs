namespace UnityEngine.Rendering.HighDefinition;

internal class GradientSkyRenderer : SkyRenderer
{
	private Material m_GradientSkyMaterial; //Field offset: 0x18
	private MaterialPropertyBlock m_PropertyBlock; //Field offset: 0x20
	private readonly int _GradientBottom; //Field offset: 0x28
	private readonly int _GradientMiddle; //Field offset: 0x2C
	private readonly int _GradientTop; //Field offset: 0x30
	private readonly int _GradientDiffusion; //Field offset: 0x34

	public GradientSkyRenderer() { }

	public virtual void Build() { }

	public virtual void Cleanup() { }

	public virtual void RenderSky(BuiltinSkyParameters builtinParams, bool renderForCubemap, bool renderSunDisk) { }

}

