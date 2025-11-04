namespace UnityEngine.Rendering.HighDefinition;

internal class ProceduralSkyRenderer : SkyRenderer
{
	private Material m_ProceduralSkyMaterial; //Field offset: 0x18
	private MaterialPropertyBlock m_PropertyBlock; //Field offset: 0x20
	private readonly int _SkyIntensity; //Field offset: 0x28
	private readonly int _PixelCoordToViewDirWS; //Field offset: 0x2C
	private readonly int _SunSizeParam; //Field offset: 0x30
	private readonly int _SunSizeConvergenceParam; //Field offset: 0x34
	private readonly int _AtmoshpereThicknessParam; //Field offset: 0x38
	private readonly int _SkyTintParam; //Field offset: 0x3C
	private readonly int _GroundColorParam; //Field offset: 0x40
	private readonly int _SunColorParam; //Field offset: 0x44
	private readonly int _SunDirectionParam; //Field offset: 0x48

	public ProceduralSkyRenderer() { }

	public virtual void Build() { }

	public virtual void Cleanup() { }

	public virtual void RenderSky(BuiltinSkyParameters builtinParams, bool renderForCubemap, bool renderSunDisk) { }

}

