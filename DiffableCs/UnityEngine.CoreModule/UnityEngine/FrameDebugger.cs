namespace UnityEngine;

[NativeHeader("Runtime/Profiler/PerformanceTools/FrameDebugger.h")]
[StaticAccessor("FrameDebugger", StaticAccessorType::DoubleColon (2))]
public static class FrameDebugger
{

	public static bool enabled
	{
		 get { } //Length: 157
	}

	public static bool get_enabled() { }

	internal static bool IsLocalEnabled() { }

	internal static bool IsRemoteEnabled() { }

}

