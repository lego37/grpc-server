namespace UnityEngine.Rendering.HighDefinition;

[Extension]
public static class ProbeRenderStepsExt
{

	public static ProbeRenderSteps FromCubeFace(CubemapFace face) { }

	public static ProbeRenderSteps FromProbeType(ProbeType probeType) { }

	[Extension]
	public static bool HasCubeFace(ProbeRenderSteps steps, CubemapFace face) { }

	[Extension]
	public static bool IsNone(ProbeRenderSteps steps) { }

	[Extension]
	public static ProbeRenderSteps LowestSetBit(ProbeRenderSteps steps) { }

}

