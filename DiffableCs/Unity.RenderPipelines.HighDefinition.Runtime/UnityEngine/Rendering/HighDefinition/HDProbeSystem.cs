namespace UnityEngine.Rendering.HighDefinition;

internal static class HDProbeSystem
{
	private static HDProbeSystemInternal s_Instance; //Field offset: 0x0

	public static int bakedProbeCount
	{
		 get { } //Length: 141
	}

	public static IEnumerable<HDProbe> bakedProbes
	{
		 get { } //Length: 111
	}

	public static ReflectionSystemParameters Parameters
	{
		 get { } //Length: 109
		 set { } //Length: 106
	}

	public static IEnumerable<HDProbe> realtimeViewDependentProbes
	{
		 get { } //Length: 111
	}

	public static IEnumerable<HDProbe> realtimeViewIndependentProbes
	{
		 get { } //Length: 111
	}

	private static HDProbeSystem() { }

	public static void AssignRenderData(HDProbe probe, RenderData renderData, Mode targetMode) { }

	private static Texture CreateAndSetRenderTargetIfRequired(HDProbe probe, Mode targetMode) { }

	public static Texture CreateRenderTargetForMode(HDProbe probe, Mode targetMode) { }

	private static void DisposeStaticInstance() { }

	public static int get_bakedProbeCount() { }

	public static IEnumerable<HDProbe> get_bakedProbes() { }

	public static ReflectionSystemParameters get_Parameters() { }

	public static IEnumerable<HDProbe> get_realtimeViewDependentProbes() { }

	public static IEnumerable<HDProbe> get_realtimeViewIndependentProbes() { }

	public static HDProbeCullState PrepareCull(Camera camera) { }

	public static void QueryCullResults(HDProbeCullState state, ref HDProbeCullingResults results) { }

	public static void RegisterProbe(HDProbe probe) { }

	public static void Render(HDProbe probe, Transform viewerTransform, Texture outTarget, out RenderData outRenderData, bool forceFlipY = false, float referenceFieldOfView = 90, float referenceAspect = 1) { }

	public static void set_Parameters(ReflectionSystemParameters value) { }

	public static void UnregisterProbe(HDProbe probe) { }

}

