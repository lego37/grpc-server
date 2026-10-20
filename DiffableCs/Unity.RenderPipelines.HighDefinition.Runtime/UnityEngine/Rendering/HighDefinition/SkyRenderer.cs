namespace UnityEngine.Rendering.HighDefinition;

public abstract class SkyRenderer
{
	private int m_LastFrameUpdate; //Field offset: 0x10
	public bool SupportDynamicSunLight; //Field offset: 0x14

	protected SkyRenderer() { }

	public abstract void Build() { }

	public abstract void Cleanup() { }

	internal bool DoUpdate(BuiltinSkyParameters parameters) { }

	protected static float GetSkyIntensity(SkySettings skySettings, DebugDisplaySettings debugSettings) { }

	[Obsolete("Please override PreRenderSky(BuiltinSkyParameters) instead.")]
	public override void PreRenderSky(BuiltinSkyParameters builtinParams, bool renderForCubemap, bool renderSunDisk) { }

	public override void PreRenderSky(BuiltinSkyParameters builtinParams) { }

	public abstract void RenderSky(BuiltinSkyParameters builtinParams, bool renderForCubemap, bool renderSunDisk) { }

	public override bool RequiresPreRender(SkySettings skySettings) { }

	[Obsolete("Please implement RequiresPreRender instead")]
	public override bool RequiresPreRenderSky(BuiltinSkyParameters builtinParams) { }

	internal void Reset() { }

	public override void SetGlobalSkyData(CommandBuffer cmd, BuiltinSkyParameters builtinParams) { }

	protected override bool Update(BuiltinSkyParameters builtinParams) { }

}

