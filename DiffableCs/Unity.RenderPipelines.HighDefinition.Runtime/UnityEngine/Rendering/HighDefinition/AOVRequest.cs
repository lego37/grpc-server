namespace UnityEngine.Rendering.HighDefinition;

public struct AOVRequest
{
	[Obsolete("Since 2019.3, use AOVRequest.NewDefault() instead.")]
	public static readonly AOVRequest default; //Field offset: 0x0
	private MaterialSharedProperty m_MaterialProperty; //Field offset: 0x0
	private LightingProperty m_LightingProperty; //Field offset: 0x4
	private DebugLightFilterMode m_LightFilterProperty; //Field offset: 0x8
	private DebugFullScreen m_DebugFullScreen; //Field offset: 0xC
	internal bool m_OverrideRenderFormat; //Field offset: 0x10

	internal bool overrideRenderFormat
	{
		internal get { } //Length: 5
	}

	private AOVRequest* thisPtr
	{
		private get { } //Length: 4
	}

	private static AOVRequest() { }

	public AOVRequest(AOVRequest other) { }

	public virtual bool Equals(object obj) { }

	public void FillDebugData(DebugDisplaySettings debug) { }

	internal bool get_overrideRenderFormat() { }

	private AOVRequest* get_thisPtr() { }

	public virtual int GetHashCode() { }

	public static AOVRequest NewDefault() { }

	public static bool op_Equality(AOVRequest a, AOVRequest b) { }

	public static bool op_Inequality(AOVRequest a, AOVRequest b) { }

	public AOVRequest SetFullscreenOutput(MaterialSharedProperty materialProperty) { }

	public AOVRequest SetFullscreenOutput(LightingProperty lightingProperty) { }

	public AOVRequest SetFullscreenOutput(DebugFullScreen debugFullScreen) { }

	public AOVRequest SetLightFilter(DebugLightFilterMode filter) { }

	public AOVRequest SetOverrideRenderFormat(bool flag) { }

}

