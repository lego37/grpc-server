namespace UnityEngine.Rendering.HighDefinition;

public static class HDRenderUtilities
{
	private static readonly Vector3[] s_GenerateRenderingSettingsFor_Rotations; //Field offset: 0x0

	private static HDRenderUtilities() { }

	public static void ComputeCameraSettingsFromProbeSettings(ProbeSettings settings, ProbeCapturePositionSettings position, out CameraSettings cameraSettings, out CameraPositionSettings cameraPositionSettings, ulong overrideSceneCullingMask, float referenceFieldOfView = 90, float referenceAspect = 1) { }

	public static RenderTexture CreatePlanarProbeDepthRenderTarget(int planarSize) { }

	public static RenderTexture CreatePlanarProbeRenderTarget(int planarSize, GraphicsFormat format) { }

	[Obsolete("Use CreateReflectionProbeRenderTarget with explicit format instead", True)]
	public static RenderTexture CreateReflectionProbeRenderTarget(int cubemapSize) { }

	public static RenderTexture CreateReflectionProbeRenderTarget(int cubemapSize, GraphicsFormat format) { }

	public static Cubemap CreateReflectionProbeTarget(int cubemapSize) { }

	private static void FixSettings(Texture target, ref ProbeSettings settings, ref ProbeCapturePositionSettings position, ref CameraSettings cameraSettings, ref CameraPositionSettings cameraPositionSettings) { }

	public static void GenerateRenderingSettingsFor(ProbeSettings settings, ProbeCapturePositionSettings position, List<CameraSettings> cameras, List<CameraPositionSettings> cameraPositions, List<CubemapFace> cameraCubeFaces, ulong overrideSceneCullingMask, ProbeRenderSteps renderSteps, bool forceFlipY = false, float referenceFieldOfView = 90, float referenceAspect = 1) { }

	private static Camera NewRenderingCamera() { }

	public static void Render(CameraSettings settings, CameraPositionSettings position, Texture target, uint staticFlags = 0) { }

	public static void Render(ProbeSettings settings, ProbeCapturePositionSettings position, Texture target, bool forceFlipY = false, bool forceInvertBackfaceCulling = false, uint staticFlags = 0, float referenceFieldOfView = 90, float referenceAspect = 1) { }

	public static void Render(ProbeSettings settings, ProbeCapturePositionSettings position, Texture target, out CameraSettings cameraSettings, out CameraPositionSettings cameraPositionSettings, bool forceFlipY = false, bool forceInvertBackfaceCulling = false, uint staticFlags = 0, float referenceFieldOfView = 90, float referenceAspect = 1) { }

}

