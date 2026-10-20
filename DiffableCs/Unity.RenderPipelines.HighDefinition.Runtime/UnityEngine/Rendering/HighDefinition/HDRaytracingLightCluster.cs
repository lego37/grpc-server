namespace UnityEngine.Rendering.HighDefinition;

internal class HDRaytracingLightCluster
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static RenderFunc<LightClusterDebugPassData> <>9__58_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <EvaluateClusterDebugView>b__58_0(LightClusterDebugPassData data, RenderGraphContext ctx) { }

	}

	private class LightClusterDebugPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int lightClusterDebugKernel; //Field offset: 0x18
		public Vector3 clusterCellSize; //Field offset: 0x1C
		public Material debugMaterial; //Field offset: 0x28
		public ComputeBufferHandle lightCluster; //Field offset: 0x30
		public ComputeShader lightClusterDebugCS; //Field offset: 0x38
		public TextureHandle depthStencilBuffer; //Field offset: 0x40
		public TextureHandle depthPyramid; //Field offset: 0x48
		public TextureHandle outputBuffer; //Field offset: 0x50

		public LightClusterDebugPassData() { }

	}

	internal const int k_MaxPlanarReflectionsOnScreen = 16; //Field offset: 0x0
	internal const int k_MaxCubeReflectionsOnScreen = 64; //Field offset: 0x0
	public static readonly int _ClusterCellSize; //Field offset: 0x0
	private const string m_LightCullKernelName = "RaytracingLightCull"; //Field offset: 0x0
	private const string m_LightClusterKernelName = "RaytracingLightCluster"; //Field offset: 0x0
	public static readonly int _LightVolumes; //Field offset: 0x4
	public static readonly int _LightVolumeCount; //Field offset: 0x8
	public static readonly int _DebugColorGradientTexture; //Field offset: 0xC
	public static readonly int _DebutLightClusterTexture; //Field offset: 0x10
	public static readonly int _RaytracingLightCullResult; //Field offset: 0x14
	public static readonly int _ClusterCenterPosition; //Field offset: 0x18
	public static readonly int _ClusterDimension; //Field offset: 0x1C
	private HDRenderPipelineRuntimeResources m_RenderPipelineResources; //Field offset: 0x10
	private HDRenderPipelineRayTracingResources m_RenderPipelineRayTracingResources; //Field offset: 0x18
	private HDRenderPipeline m_RenderPipeline; //Field offset: 0x20
	private LightVolume[] m_LightVolumesCPUArray; //Field offset: 0x28
	private ComputeBuffer m_LightVolumeGPUArray; //Field offset: 0x30
	private ComputeBuffer m_LightCullResult; //Field offset: 0x38
	private ComputeBuffer m_LightCluster; //Field offset: 0x40
	private List<LightData> m_LightDataCPUArray; //Field offset: 0x48
	private ComputeBuffer m_LightDataGPUArray; //Field offset: 0x50
	private List<EnvLightData> m_EnvLightDataCPUArray; //Field offset: 0x58
	private ComputeBuffer m_EnvLightDataGPUArray; //Field offset: 0x60
	private Material m_DebugMaterial; //Field offset: 0x68
	private int m_NumLightsPerCell; //Field offset: 0x70
	private Vector3 minClusterPos; //Field offset: 0x74
	private Vector3 maxClusterPos; //Field offset: 0x80
	private Vector3 clusterCellSize; //Field offset: 0x8C
	private Vector3 clusterCenter; //Field offset: 0x98
	private Vector3 clusterDimension; //Field offset: 0xA4
	private int punctualLightCount; //Field offset: 0xB0
	private int areaLightCount; //Field offset: 0xB4
	private int envLightCount; //Field offset: 0xB8
	private int totalLightCount; //Field offset: 0xBC
	private Bounds bounds; //Field offset: 0xC0
	private Vector3 minBounds; //Field offset: 0xD8
	private Vector3 maxBounds; //Field offset: 0xE4
	private Matrix4x4 localToWorldMatrix; //Field offset: 0xF0
	private VisibleLight visibleLight; //Field offset: 0x130
	private Light lightComponent; //Field offset: 0x1A8
	private EnvLightReflectionDataRT m_EnvLightReflectionDataRT; //Field offset: 0x1B0

	private static HDRaytracingLightCluster() { }

	public HDRaytracingLightCluster() { }

	public void BindLightClusterData(CommandBuffer cmd) { }

	private void BuildEnvLightData(CommandBuffer cmd, HDCamera hdCamera, HDRayTracingLights lights) { }

	private void BuildGPULightVolumes(HDCamera hdCamera, HDRayTracingLights rayTracingLights) { }

	private void BuildLightCluster(HDCamera hdCamera, CommandBuffer cmd) { }

	public void BuildLightClusterBuffer(CommandBuffer cmd, HDCamera hdCamera, HDRayTracingLights rayTracingLights) { }

	private void BuildLightData(CommandBuffer cmd, HDCamera hdCamera, HDRayTracingLights rayTracingLights, DebugDisplaySettings debugDisplaySettings) { }

	public void BuildRayTracingLightData(CommandBuffer cmd, HDCamera hdCamera, HDRayTracingLights rayTracingLights, DebugDisplaySettings debugDisplaySettings) { }

	public void CullForRayTracing(HDCamera hdCamera, HDRayTracingLights rayTracingLights) { }

	private void CullLights(CommandBuffer cmd) { }

	public void EvaluateClusterDebugView(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthStencilBuffer, TextureHandle depthPyramid) { }

	private void EvaluateClusterVolume(HDCamera hdCamera) { }

	public int GetAreaLightCount() { }

	public ComputeBuffer GetCluster() { }

	public Vector3 GetClusterCellSize() { }

	public int GetEnvLightCount() { }

	public ComputeBuffer GetEnvLightDatas() { }

	public ComputeBuffer GetLightDatas() { }

	public int GetLightPerCellCount() { }

	public Vector3 GetMaxClusterPos() { }

	public Vector3 GetMinClusterPos() { }

	public int GetPunctualLightCount() { }

	public void Initialize(HDRenderPipeline renderPipeline) { }

	private void InvalidateCluster() { }

	private void OOBBToAABBBounds(Vector3 centerWS, Vector3 extents, Vector3 up, Vector3 right, Vector3 forward, ref Bounds outBounds) { }

	public void ReleaseResources() { }

	public void ReserveCookieAtlasSlots(HDRayTracingLights rayTracingLights) { }

	private void ResizeClusterBuffer(int bufferSize) { }

	private void ResizeCullResultBuffer(int numLights) { }

	private void ResizeEnvLightDataBuffer(int numEnvLights) { }

	private void ResizeLightDataBuffer(int numLights) { }

	private void ResizeVolumeBuffer(int numLights) { }

	private void SetCubeReflectionDataRT(int index, ref Vector4 scaleOffset) { }

	private void SetPlanarReflectionDataRT(int index, ref Matrix4x4 vp, ref Vector4 scaleOffset) { }

}

