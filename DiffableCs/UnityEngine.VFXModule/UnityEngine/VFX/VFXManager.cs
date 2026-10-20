namespace UnityEngine.VFX;

[NativeHeader("Modules/VFX/Public/ScriptBindings/VFXManagerBindings.h")]
[NativeHeader("Modules/VFX/Public/VFXManager.h")]
[RequiredByNativeCode]
[StaticAccessor("GetVFXManager()", StaticAccessorType::Dot (0))]
public static class VFXManager
{
	private static readonly VFXCameraXRSettings kDefaultCameraXRSettings; //Field offset: 0x0

	public static float fixedTimeStep
	{
		 get { } //Length: 69
	}

	public static float maxDeltaTime
	{
		 get { } //Length: 69
	}

	internal static float maxScrubTime
	{
		internal get { } //Length: 69
	}

	internal static ScriptableObject runtimeResources
	{
		internal get { } //Length: 69
	}

	private static VFXManager() { }

	public static float get_fixedTimeStep() { }

	public static float get_maxDeltaTime() { }

	internal static float get_maxScrubTime() { }

	internal static ScriptableObject get_runtimeResources() { }

	private static void Internal_ProcessCameraCommand(Camera cam, CommandBuffer cmd, VFXCameraXRSettings camXRSettings, IntPtr cullResults) { }

	private static void Internal_ProcessCameraCommand_Injected(Camera cam, CommandBuffer cmd, ref VFXCameraXRSettings camXRSettings, IntPtr cullResults) { }

	public static VFXCameraBufferTypes IsCameraBufferNeeded(Camera cam) { }

	public static void PrepareCamera(Camera cam, VFXCameraXRSettings camXRSettings) { }

	private static void PrepareCamera_Injected(Camera cam, ref VFXCameraXRSettings camXRSettings) { }

	public static void ProcessCameraCommand(Camera cam, CommandBuffer cmd, VFXCameraXRSettings camXRSettings, CullingResults results) { }

	public static void SetCameraBuffer(Camera cam, VFXCameraBufferTypes type, Texture buffer, int x, int y, int width, int height) { }

}

