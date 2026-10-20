namespace UnityEngine.Rendering.HighDefinition;

[Extension]
internal static class DebugLightHierarchyExtensions
{

	[Extension]
	[IgnoreWarning(1370)]
	public static bool IsEnabledFor(DebugLightFilterMode mode, GPULightType gpuLightType, SpotLightShape spotLightShape) { }

	[Extension]
	public static bool IsEnabledFor(DebugLightFilterMode mode, ProbeType probeType) { }

}

