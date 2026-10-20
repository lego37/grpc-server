namespace UnityEngine.Rendering.HighDefinition;

public abstract class CloudRenderer
{
	private int m_LastFrameUpdate; //Field offset: 0x10
	public bool SupportDynamicSunLight; //Field offset: 0x14

	protected CloudRenderer() { }

	public abstract void Build() { }

	public abstract void Cleanup() { }

	internal bool DoUpdate(BuiltinSkyParameters parameters) { }

	public override bool GetSunLightCookieParameters(CloudSettings settings, ref CookieParameters cookieParams) { }

	public override void PreRenderClouds(BuiltinSkyParameters builtinParams, bool renderForCubemap) { }

	public abstract void RenderClouds(BuiltinSkyParameters builtinParams, bool renderForCubemap) { }

	public override void RenderSunLightCookie(BuiltinSunCookieParameters builtinParams) { }

	public override bool RequiresPreRenderClouds(BuiltinSkyParameters builtinParams) { }

	internal void Reset() { }

	protected override bool Update(BuiltinSkyParameters builtinParams) { }

}

