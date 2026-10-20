namespace UnityEngine;

[NativeHeader("Runtime/Graphics/QualitySettings.h")]
[NativeHeader("Runtime/Misc/PlayerSettings.h")]
[StaticAccessor("GetQualitySettings()", StaticAccessorType::Dot (0))]
public sealed class QualitySettings : object
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action<Int32, Int32> activeQualityLevelChanged; //Field offset: 0x0

	public static ColorSpace activeColorSpace
	{
		[NativeName("GetColorSpace")]
		[StaticAccessor("GetPlayerSettings()", StaticAccessorType::Dot (0))]
		 get { } //Length: 69
	}

	public static ColorSpace desiredColorSpace
	{
		[NativeName("GetColorSpace")]
		[StaticAccessor("GetPlayerSettings()", StaticAccessorType::Dot (0))]
		 get { } //Length: 69
	}

	public static int globalTextureMipmapLimit
	{
		 set { } //Length: 76
	}

	[NativeName("RenderPipeline")]
	private static ScriptableObject INTERNAL_renderPipeline
	{
		private get { } //Length: 69
		private set { } //Length: 78
	}

	[NativeProperty("LODBias")]
	public static float lodBias
	{
		 get { } //Length: 69
		 set { } //Length: 85
	}

	public static int maximumLODLevel
	{
		 get { } //Length: 69
		 set { } //Length: 76
	}

	[NativeProperty("QualitySettingsNames")]
	public static String[] names
	{
		 get { } //Length: 69
	}

	public static int pixelLightCount
	{
		 get { } //Length: 69
		 set { } //Length: 76
	}

	public static RenderPipelineAsset renderPipeline
	{
		 get { } //Length: 180
		 set { } //Length: 78
	}

	[NativeProperty("ShadowmaskMode")]
	public static ShadowmaskMode shadowmaskMode
	{
		 get { } //Length: 69
		 set { } //Length: 76
	}

	public static float shadowNearPlaneOffset
	{
		 get { } //Length: 69
	}

	public static int vSyncCount
	{
		 get { } //Length: 69
		 set { } //Length: 76
	}

	[NativeName("GetColorSpace")]
	[StaticAccessor("GetPlayerSettings()", StaticAccessorType::Dot (0))]
	public static ColorSpace get_activeColorSpace() { }

	[NativeName("GetColorSpace")]
	[StaticAccessor("GetPlayerSettings()", StaticAccessorType::Dot (0))]
	public static ColorSpace get_desiredColorSpace() { }

	private static ScriptableObject get_INTERNAL_renderPipeline() { }

	public static float get_lodBias() { }

	public static int get_maximumLODLevel() { }

	public static String[] get_names() { }

	public static int get_pixelLightCount() { }

	public static RenderPipelineAsset get_renderPipeline() { }

	public static ShadowmaskMode get_shadowmaskMode() { }

	public static float get_shadowNearPlaneOffset() { }

	public static int get_vSyncCount() { }

	[NativeName("GetCurrentIndex")]
	public static int GetQualityLevel() { }

	[RequiredByNativeCode]
	internal static void OnActiveQualityLevelChanged(int previousQualityLevel, int currentQualityLevel) { }

	public static void set_globalTextureMipmapLimit(int value) { }

	private static void set_INTERNAL_renderPipeline(ScriptableObject value) { }

	public static void set_lodBias(float value) { }

	public static void set_maximumLODLevel(int value) { }

	public static void set_pixelLightCount(int value) { }

	public static void set_renderPipeline(RenderPipelineAsset value) { }

	public static void set_shadowmaskMode(ShadowmaskMode value) { }

	public static void set_vSyncCount(int value) { }

	[NativeName("SetLODSettings")]
	public static void SetLODSettings(float lodBias, int maximumLODLevel, bool setDirty = true) { }

	[NativeName("SetCurrentIndex")]
	public static void SetQualityLevel(int index, bool applyExpensiveChanges) { }

	public static void SetQualityLevel(int index) { }

}

