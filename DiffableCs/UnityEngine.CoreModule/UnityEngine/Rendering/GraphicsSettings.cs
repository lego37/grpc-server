namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Camera/GraphicsSettings.h")]
[StaticAccessor("GetGraphicsSettings()", StaticAccessorType::Dot (0))]
public sealed class GraphicsSettings : object
{

	public static RenderPipelineAsset currentRenderPipeline
	{
		 get { } //Length: 180
	}

	public static uint defaultRenderingLayerMask
	{
		 get { } //Length: 69
		 set { } //Length: 76
	}

	public static RenderPipelineAsset defaultRenderPipeline
	{
		 get { } //Length: 180
		 set { } //Length: 78
	}

	[NativeName("CurrentRenderPipeline")]
	private static ScriptableObject INTERNAL_currentRenderPipeline
	{
		private get { } //Length: 69
	}

	[NativeName("DefaultRenderPipeline")]
	private static ScriptableObject INTERNAL_defaultRenderPipeline
	{
		private get { } //Length: 69
		private set { } //Length: 78
	}

	public static bool lightsUseColorTemperature
	{
		 get { } //Length: 69
		 set { } //Length: 78
	}

	public static bool lightsUseLinearIntensity
	{
		 get { } //Length: 69
		 set { } //Length: 78
	}

	public static RenderPipelineAsset renderPipelineAsset
	{
		 get { } //Length: 9
		 set { } //Length: 78
	}

	public static bool useScriptableRenderPipelineBatching
	{
		 get { } //Length: 69
		 set { } //Length: 78
	}

	public static RenderPipelineAsset get_currentRenderPipeline() { }

	public static uint get_defaultRenderingLayerMask() { }

	public static RenderPipelineAsset get_defaultRenderPipeline() { }

	private static ScriptableObject get_INTERNAL_currentRenderPipeline() { }

	private static ScriptableObject get_INTERNAL_defaultRenderPipeline() { }

	public static bool get_lightsUseColorTemperature() { }

	public static bool get_lightsUseLinearIntensity() { }

	public static RenderPipelineAsset get_renderPipelineAsset() { }

	public static bool get_useScriptableRenderPipelineBatching() { }

	[NativeName("GetSettingsForRenderPipeline")]
	private static object GetSettingsForRenderPipeline(string renderpipelineName) { }

	public static RenderPipelineGlobalSettings GetSettingsForRenderPipeline() { }

	public static bool HasShaderDefine(GraphicsTier tier, BuiltinShaderDefine defineHash) { }

	public static bool HasShaderDefine(BuiltinShaderDefine defineHash) { }

	[NativeName("RegisterRenderPipelineSettings")]
	private static void RegisterRenderPipeline(string renderpipelineName, object settings) { }

	public static void RegisterRenderPipelineSettings(RenderPipelineGlobalSettings settings) { }

	public static void set_defaultRenderingLayerMask(uint value) { }

	public static void set_defaultRenderPipeline(RenderPipelineAsset value) { }

	private static void set_INTERNAL_defaultRenderPipeline(ScriptableObject value) { }

	public static void set_lightsUseColorTemperature(bool value) { }

	public static void set_lightsUseLinearIntensity(bool value) { }

	public static void set_renderPipelineAsset(RenderPipelineAsset value) { }

	public static void set_useScriptableRenderPipelineBatching(bool value) { }

	[NativeName("UnregisterRenderPipelineSettings")]
	private static void UnregisterRenderPipeline(string renderpipelineName) { }

	public static void UnregisterRenderPipelineSettings() { }

}

