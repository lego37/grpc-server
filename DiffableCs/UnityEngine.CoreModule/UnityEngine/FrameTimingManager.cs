namespace UnityEngine;

[StaticAccessor("GetUncheckedRealGfxDevice().GetFrameTimingManager()", StaticAccessorType::Dot (0))]
public static class FrameTimingManager
{

	public static void CaptureFrameTimings() { }

	public static uint GetLatestTimings(uint numFrames, FrameTiming[] timings) { }

	[StaticAccessor("FrameTimingManager", StaticAccessorType::DoubleColon (2))]
	public static bool IsFeatureEnabled() { }

}

