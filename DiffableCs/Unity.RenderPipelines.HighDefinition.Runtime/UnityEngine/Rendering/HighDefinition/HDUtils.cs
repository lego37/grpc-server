namespace UnityEngine.Rendering.HighDefinition;

public class HDUtils
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public Type baseType; //Field offset: 0x10

		public <>c__DisplayClass20_0() { }

		internal bool <GetRenderPipelineMaterialList>b__0(Type t) { }

	}

	public struct PackedMipChainInfo
	{
		public Vector2Int textureSize; //Field offset: 0x0
		public int mipLevelCount; //Field offset: 0x8
		public Vector2Int[] mipLevelSizes; //Field offset: 0x10
		public Vector2Int[] mipLevelOffsets; //Field offset: 0x18
		private Vector2 cachedTextureScale; //Field offset: 0x20
		private Vector2Int cachedHardwareTextureSize; //Field offset: 0x28
		private bool m_OffsetBufferWillNeedUpdate; //Field offset: 0x30

		public void Allocate() { }

		public void ComputePackedMipChainInfo(Vector2Int viewportSize) { }

		public ComputeBuffer GetOffsetBufferData(ComputeBuffer mipLevelOffsetsBuffer) { }

	}

	internal const SortingCriteria k_OpaqueSortingCriteria = 51; //Field offset: 0x0
	private static List<CustomPassVolume> m_TempCustomPassVolumeList; //Field offset: 0x0
	private static Texture3D m_ClearTexture3D; //Field offset: 0x8
	private static RTHandle m_ClearTexture3DRTH; //Field offset: 0x10
	private static Dictionary<GraphicsFormat, Int32> graphicsFormatSizeCache; //Field offset: 0x18

	public static Texture3D clearTexture3D
	{
		 get { } //Length: 1068
	}

	public static RTHandle clearTexture3DRTH
	{
		 get { } //Length: 631
	}

	public static RenderPipelineSettings hdrpSettings
	{
		 get { } //Length: 239
	}

	internal static HDAdditionalCameraData s_DefaultHDAdditionalCameraData
	{
		internal get { } //Length: 53
	}

	internal static HDAdditionalLightData s_DefaultHDAdditionalLightData
	{
		internal get { } //Length: 53
	}

	internal static HDAdditionalReflectionData s_DefaultHDAdditionalReflectionData
	{
		internal get { } //Length: 53
	}

	private static HDUtils() { }

	public HDUtils() { }

	public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, Rect destViewport, float mipLevel = 0, bool bilinear = false) { }

	public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, Vector4 scaleBias, float mipLevel = 0, bool bilinear = false) { }

	public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, Material material, int pass) { }

	public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, float mipLevel = 0, bool bilinear = false) { }

	public static void BlitCameraTexture2D(CommandBuffer cmd, RTHandle source, RTHandle destination, float mipLevel = 0, bool bilinear = false) { }

	internal static void BlitColorAndDepth(CommandBuffer cmd, Texture sourceColor, RenderTexture sourceDepth, Vector4 scaleBias, float mipLevel, bool blitDepth) { }

	public static void BlitOctahedralWithPadding(CommandBuffer cmd, Texture source, Vector2 textureSize, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels) { }

	public static void BlitOctahedralWithPaddingMultiply(CommandBuffer cmd, Texture source, Vector2 textureSize, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels) { }

	public static void BlitQuad(CommandBuffer cmd, Texture source, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear) { }

	public static void BlitQuadWithPadding(CommandBuffer cmd, Texture source, Vector2 textureSize, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels) { }

	public static void BlitQuadWithPaddingMultiply(CommandBuffer cmd, Texture source, Vector2 textureSize, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels) { }

	private static void BlitTexture(CommandBuffer cmd, RTHandle source, Vector4 scaleBias, Material material, int pass) { }

	public static void BlitTexture(CommandBuffer cmd, RTHandle source, Vector4 scaleBias, float mipLevel, bool bilinear) { }

	public static void BlitTexture2D(CommandBuffer cmd, RTHandle source, Vector4 scaleBias, float mipLevel, bool bilinear) { }

	internal static void CheckRTCreated(RenderTexture rt) { }

	internal static float ClampFOV(float fov) { }

	internal static string ComputeCameraName(string cameraName) { }

	internal static float ComputeLinearDistanceFade(float distanceToCamera, float fadeDistance) { }

	internal static Matrix4x4 ComputePixelCoordToWorldSpaceViewDirectionMatrix(float verticalFoV, Vector2 lensShift, Vector4 screenSize, Matrix4x4 worldToViewMatrix, bool renderToCubemap, float aspectRatio = -1, bool isOrthographic = false) { }

	internal static string ComputeProbeCameraName(string probeName, int face, string viewerName) { }

	internal static float ComputeViewportLimit(int viewportSize, int bufferSize) { }

	internal static float ComputeViewportScale(int viewportSize, int bufferSize) { }

	internal static Vector4 ComputeViewportScaleAndLimit(Vector2Int viewportSize, Vector2Int bufferSize) { }

	internal static float ComputeWeightedLinearFadeDistance(Vector3 position1, Vector3 position2, float weight, float fadeDistance) { }

	internal static float ComputZPlaneTexelSpacing(float planeDepth, float verticalFoV, float resolutionY) { }

	internal static Vector4 ConvertGUIDToVector4(string guid) { }

	internal static void ConvertHDRColorToLDR(Color hdr, out Color ldr, out float intensity) { }

	internal static string ConvertVector4ToGUID(Vector4 vector) { }

	internal static void DisplayMessageNotification(string msg) { }

	internal static int DivRoundUp(int x, int y) { }

	public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RenderTargetIdentifier[] colorBuffers, RTHandle depthStencilBuffer, MaterialPropertyBlock properties = null, int shaderPassId = 0) { }

	public static void DrawFullScreen(CommandBuffer commandBuffer, Rect viewport, Material material, RenderTargetIdentifier destination, CubemapFace cubemapFace, MaterialPropertyBlock properties = null, int shaderPassId = 0, int depthSlice = -1) { }

	public static void DrawFullScreen(CommandBuffer commandBuffer, Rect viewport, Material material, RenderTargetIdentifier destination, MaterialPropertyBlock properties = null, int shaderPassId = 0, int depthSlice = -1) { }

	public static void DrawFullScreen(CommandBuffer commandBuffer, Rect viewport, Material material, RenderTargetIdentifier destination, RTHandle depthStencilBuffer, MaterialPropertyBlock properties = null, int shaderPassId = 0) { }

	public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RTHandle colorBuffer, RTHandle depthStencilBuffer, MaterialPropertyBlock properties = null, int shaderPassId = 0) { }

	public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RTHandle colorBuffer, MaterialPropertyBlock properties = null, int shaderPassId = 0) { }

	[Obsolete("Please use CoreUtils.DrawRendererList instead.")]
	public static void DrawRendererList(ScriptableRenderContext renderContext, CommandBuffer cmd, RendererList rendererList) { }

	public static Texture3D get_clearTexture3D() { }

	public static RTHandle get_clearTexture3DRTH() { }

	public static RenderPipelineSettings get_hdrpSettings() { }

	internal static HDAdditionalCameraData get_s_DefaultHDAdditionalCameraData() { }

	internal static HDAdditionalLightData get_s_DefaultHDAdditionalLightData() { }

	internal static HDAdditionalReflectionData get_s_DefaultHDAdditionalReflectionData() { }

	[Obsolete("Use GetRendererConfiguration() instead. #from(23.2).")]
	public static PerObjectData GetBakedLightingRenderConfig() { }

	[Obsolete("Use GetRendererConfiguration() instead. #from(23.2).")]
	public static PerObjectData GetBakedLightingWithShadowMaskRenderConfig() { }

	public static Material GetBlitMaterial(TextureDimension dimension, bool singleSlice = false) { }

	internal static string GetCorePath() { }

	internal static int GetFormatSizeInBytes(GraphicsFormat format) { }

	internal static string GetHDRenderPipelinePath() { }

	internal static Vector4 GetMouseClickCoordinates(HDCamera camera) { }

	internal static Vector4 GetMouseCoordinates(HDCamera camera) { }

	public static PerObjectData GetRendererConfiguration(bool apv, bool shadowMask) { }

	internal static List<RenderPipelineMaterial> GetRenderPipelineMaterialList() { }

	internal static int GetRuntimeDebugPanelWidth(HDCamera hdCamera) { }

	internal static void GetScaleAndBiasForLinearDistanceFade(float fadeDistance, out float scale, out float bias) { }

	internal static ulong GetSceneCullingMaskFromCamera(Camera camera) { }

	internal static int GetTextureHash(Texture texture) { }

	internal static string GetUnsupportedAPIMessage(string graphicAPI) { }

	internal static string GetVFXPath() { }

	internal static float InterpolateOrientation(float fromValue, float toValue, float t) { }

	internal static bool IsMacOSVersionAtLeast(string os, int majorVersion, int minorVersion, int patchVersion) { }

	internal static bool IsOperatingSystemSupported(string os) { }

	internal static bool IsProjectionMatrixAsymmetric(in Matrix4x4 matrix) { }

	internal static bool IsQuaternionValid(Quaternion q) { }

	internal static bool IsRegularPreviewCamera(Camera camera) { }

	internal static bool IsSupportedGraphicDevice(GraphicsDeviceType graphicDevice) { }

	public static Color NormalizeColor(Color color) { }

	internal static bool PostProcessIsFinalPass(HDCamera hdCamera, AOVRequestData aovRequest) { }

	internal static float ProjectionMatrixAspect(in Matrix4x4 matrix) { }

	internal static void ReleaseComponentSingletons() { }

	internal static void RestoreRenderPipelineAsset(bool wasUnsetFromQuality, RenderPipelineAsset renderPipelineAsset) { }

	internal static RenderPipelineAsset SwitchToBuiltinRenderPipeline(out bool assetWasFromQuality) { }

	internal static HDAdditionalCameraData TryGetAdditionalCameraDataOrDefault(Camera camera) { }

	internal static bool WillCustomPassBeExecuted(HDCamera hdCamera, CustomPassInjectionPoint injectionPoint) { }

}

