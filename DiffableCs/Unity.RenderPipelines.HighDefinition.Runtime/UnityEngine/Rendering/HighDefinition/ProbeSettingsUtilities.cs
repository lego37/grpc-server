namespace UnityEngine.Rendering.HighDefinition;

public static class ProbeSettingsUtilities
{
	public enum PositionMode
	{
		UseProbeTransform = 0,
		MirrorReferenceTransformWithProbePlane = 1,
	}


	internal static void ApplyMirroredReferenceTransform(ref ProbeSettings settings, ref ProbeCapturePositionSettings probePosition, ref CameraSettings cameraSettings, ref CameraPositionSettings cameraPosition) { }

	internal static void ApplyObliqueNearClipPlane(ref ProbeSettings settings, ref ProbeCapturePositionSettings probePosition, ref CameraSettings cameraSettings, ref CameraPositionSettings cameraPosition) { }

	internal static void ApplyPlanarFrustumHandling(ref ProbeSettings settings, ref ProbeCapturePositionSettings probePosition, ref CameraSettings cameraSettings, ref CameraPositionSettings cameraPosition, float referenceFieldOfView, float referenceAspect) { }

	public static void ApplySettings(ref ProbeSettings settings, ref ProbeCapturePositionSettings probePosition, ref CameraSettings cameraSettings, ref CameraPositionSettings cameraPosition, float referenceFieldOfView = 90, float referenceAspect = 1) { }

}

