namespace UnityEngine.Rendering.HighDefinition;

internal class HDRISkyRenderer : SkyRenderer
{
	private Material m_SkyHDRIMaterial; //Field offset: 0x18
	private MaterialPropertyBlock m_PropertyBlock; //Field offset: 0x20
	private float scrollFactor; //Field offset: 0x28
	private float lastTime; //Field offset: 0x2C
	private int m_RenderCubemapID; //Field offset: 0x30
	private int m_RenderFullscreenSkyID; //Field offset: 0x34
	private int m_RenderFullscreenSkyWithBackplateID; //Field offset: 0x38
	private int m_RenderDepthOnlyFullscreenSkyWithBackplateID; //Field offset: 0x3C

	public HDRISkyRenderer() { }

	public virtual void Build() { }

	public virtual void Cleanup() { }

	private Vector4 GetBackplateParameters0(HDRISky hdriSky) { }

	private Vector4 GetBackplateParameters1(float backplatePhi, HDRISky hdriSky) { }

	private Vector4 GetBackplateParameters2(HDRISky hdriSky) { }

	private void GetParameters(out float intensity, out float phi, out float backplatePhi, BuiltinSkyParameters builtinParams, HDRISky hdriSky) { }

	public virtual void PreRenderSky(BuiltinSkyParameters builtinParams) { }

	public virtual void RenderSky(BuiltinSkyParameters builtinParams, bool renderForCubemap, bool renderSunDisk) { }

	public virtual bool RequiresPreRender(SkySettings skySettings) { }

}

