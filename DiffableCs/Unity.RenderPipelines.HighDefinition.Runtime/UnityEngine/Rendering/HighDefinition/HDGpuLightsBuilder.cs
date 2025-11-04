namespace UnityEngine.Rendering.HighDefinition;

internal class HDGpuLightsBuilder
{
	[BurstCompile]
	public struct CreateGpuLightDataJob : IJobParallelFor
	{
		[ReadOnly]
		public int totalLightCounts; //Field offset: 0x0
		[ReadOnly]
		public int outputLightCounts; //Field offset: 0x4
		[ReadOnly]
		public int outputDirectionalLightCounts; //Field offset: 0x8
		[ReadOnly]
		public int outputLightBoundsCount; //Field offset: 0xC
		[ReadOnly]
		public CreateGpuLightDataJobGlobalConfig globalConfig; //Field offset: 0x10
		[ReadOnly]
		public Vector3 cameraPos; //Field offset: 0x20
		[ReadOnly]
		public int directionalSortedLightCounts; //Field offset: 0x2C
		[ReadOnly]
		public bool isPbrSkyActive; //Field offset: 0x30
		[ReadOnly]
		public int precomputedAtmosphericAttenuation; //Field offset: 0x34
		[ReadOnly]
		public int defaultDataIndex; //Field offset: 0x38
		[ReadOnly]
		public int viewCounts; //Field offset: 0x3C
		[ReadOnly]
		public bool useCameraRelativePosition; //Field offset: 0x40
		[ReadOnly]
		public Vector3 planetCenterPosition; //Field offset: 0x44
		[ReadOnly]
		public float planetaryRadius; //Field offset: 0x50
		[ReadOnly]
		public float airScaleHeight; //Field offset: 0x54
		[ReadOnly]
		public float aerosolScaleHeight; //Field offset: 0x58
		[ReadOnly]
		public Vector3 airExtinctionCoefficient; //Field offset: 0x5C
		[ReadOnly]
		public float aerosolExtinctionCoefficient; //Field offset: 0x68
		[ReadOnly]
		public float maxShadowDistance; //Field offset: 0x6C
		[NativeDisableContainerSafetyRestriction]
		public NativeArray<HDLightRenderData> lightRenderDataArray; //Field offset: 0x70
		[ReadOnly]
		public NativeArray<UInt32> sortKeys; //Field offset: 0x80
		[ReadOnly]
		public NativeArray<HDProcessedVisibleLight> processedEntities; //Field offset: 0x90
		[ReadOnly]
		public NativeArray<VisibleLight> visibleLights; //Field offset: 0xA0
		[ReadOnly]
		public NativeArray<LightBakingOutput> visibleLightBakingOutput; //Field offset: 0xB0
		[ReadOnly]
		public NativeArray<LightShadowCasterMode> visibleLightShadowCasterMode; //Field offset: 0xC0
		[NativeDisableContainerSafetyRestriction]
		[WriteOnly]
		public NativeArray<LightData> lights; //Field offset: 0xD0
		[NativeDisableContainerSafetyRestriction]
		[WriteOnly]
		public NativeArray<DirectionalLightData> directionalLights; //Field offset: 0xE0
		[NativeDisableContainerSafetyRestriction]
		[WriteOnly]
		public NativeArray<LightsPerView> lightsPerView; //Field offset: 0xF0
		[NativeDisableContainerSafetyRestriction]
		[WriteOnly]
		public NativeArray<SFiniteLightBound> lightBounds; //Field offset: 0x100
		[NativeDisableContainerSafetyRestriction]
		[WriteOnly]
		public NativeArray<LightVolumeData> lightVolumes; //Field offset: 0x110
		[NativeDisableContainerSafetyRestriction]
		[WriteOnly]
		public NativeArray<Int32> gpuLightCounters; //Field offset: 0x120

		private void ComputeLightVolumeDataAndBound(LightCategory lightCategory, GPULightType gpuLightType, LightVolumeType lightVolumeType, in VisibleLight light, in LightData lightData, in Vector3 lightDimensions, in Matrix4x4 worldToView, int outputIndex) { }

		private void ConvertDirectionalLightToGPUFormat(int outputIndex, int lightIndex, LightCategory lightCategory, GPULightType gpuLightType, LightVolumeType lightVolumeType) { }

		public static void ConvertLightToGPUFormat(LightCategory lightCategory, GPULightType gpuLightType, in CreateGpuLightDataJobGlobalConfig globalConfig, LightShadowCasterMode visibleLightShadowCasterMode, in LightBakingOutput visibleLightBakingOutput, in VisibleLight light, in HDProcessedVisibleLight processedEntity, in HDLightRenderData lightRenderData, out Vector3 lightDimensions, ref LightData lightData) { }

		public override void Execute(int index) { }

		private static Vector3 GetLightColor(in VisibleLight light) { }

		private HDLightRenderData GetLightData(int dataIndex) { }

		private static uint GetLightLayer(bool lightLayersEnabled, in HDLightRenderData lightRenderData) { }

		private void IncrementCounter(GPULightTypeCountSlots counterSlot) { }

		private void StoreAndConvertLightToGPUFormat(int outputIndex, int lightIndex, LightCategory lightCategory, GPULightType gpuLightType, LightVolumeType lightVolumeType) { }

	}

	public struct CreateGpuLightDataJobGlobalConfig
	{
		public bool lightLayersEnabled; //Field offset: 0x0
		public float specularGlobalDimmer; //Field offset: 0x4
		public int invalidScreenSpaceShadowIndex; //Field offset: 0x8
		public float maxShadowFadeDistance; //Field offset: 0xC

		public static CreateGpuLightDataJobGlobalConfig Create(HDCamera hdCamera, HDShadowSettings hdShadowSettings) { }

	}

	public enum GPULightTypeCountSlots
	{
		Directional = 0,
		Punctual = 1,
		Area = 2,
	}

	internal struct LightsPerView
	{
		public Matrix4x4 worldToView; //Field offset: 0x0
		public int boundsOffset; //Field offset: 0x40
		public int boundsCount; //Field offset: 0x44

	}

	public const int ArrayCapacity = 100; //Field offset: 0x0
	private NativeArray<LightsPerView> m_LightsPerView; //Field offset: 0x10
	private int m_LighsPerViewCapacity; //Field offset: 0x20
	private int m_LightsPerViewCount; //Field offset: 0x24
	private NativeArray<SFiniteLightBound> m_LightBounds; //Field offset: 0x28
	private NativeArray<LightVolumeData> m_LightVolumes; //Field offset: 0x38
	private int m_LightBoundsCapacity; //Field offset: 0x48
	private int m_LightBoundsCount; //Field offset: 0x4C
	private NativeArray<LightData> m_Lights; //Field offset: 0x50
	private int m_LightCapacity; //Field offset: 0x60
	private int m_LightCount; //Field offset: 0x64
	private NativeArray<DirectionalLightData> m_DirectionalLights; //Field offset: 0x68
	private int m_DirectionalLightCapacity; //Field offset: 0x78
	private int m_DirectionalLightCount; //Field offset: 0x7C
	private NativeArray<Int32> m_LightTypeCounters; //Field offset: 0x80
	private HDRenderPipelineAsset m_Asset; //Field offset: 0x90
	private HDShadowManager m_ShadowManager; //Field offset: 0x98
	private LightLoopTextureCaches m_TextureCaches; //Field offset: 0xA0
	private HashSet<HDAdditionalLightData> m_ScreenSpaceShadowsUnion; //Field offset: 0xA8
	private int m_CurrentShadowSortedSunLightIndex; //Field offset: 0xB0
	private ShadowMapFlags m_CurrentSunShadowMapFlags; //Field offset: 0xB4
	private DirectionalLightData m_CurrentSunLightDirectionalLightData; //Field offset: 0xB8
	private int m_ContactShadowIndex; //Field offset: 0x1A4
	private int m_ScreenSpaceShadowIndex; //Field offset: 0x1A8
	private int m_ScreenSpaceShadowChannelSlot; //Field offset: 0x1AC
	private int m_DebugSelectedLightShadowIndex; //Field offset: 0x1B0
	private int m_DebugSelectedLightShadowCount; //Field offset: 0x1B4
	private ScreenSpaceShadowData[] m_CurrentScreenSpaceShadowData; //Field offset: 0x1B8
	private int m_BoundsEyeDataOffset; //Field offset: 0x1C0
	private JobHandle m_CreateGpuLightDataJobHandle; //Field offset: 0x1C8

	public int allLightBoundsCount
	{
		 get { } //Length: 11
	}

	public int areaLightCount
	{
		 get { } //Length: 69
	}

	public int boundsEyeDataOffset
	{
		 get { } //Length: 7
	}

	public int contactShadowIndex
	{
		 get { } //Length: 7
	}

	public ScreenSpaceShadowData[] currentScreenSpaceShadowData
	{
		 get { } //Length: 8
	}

	public int currentShadowSortedSunLightIndex
	{
		 get { } //Length: 7
	}

	public DirectionalLightData currentSunLightDirectionalLightData
	{
		 get { } //Length: 152
	}

	public ShadowMapFlags currentSunShadowMapFlags
	{
		 get { } //Length: 7
	}

	public int debugSelectedLightShadowCount
	{
		 get { } //Length: 7
	}

	public int debugSelectedLightShadowIndex
	{
		 get { } //Length: 7
	}

	public int directionalLightCount
	{
		 get { } //Length: 68
	}

	public NativeArray<DirectionalLightData> directionalLights
	{
		 get { } //Length: 11
	}

	public NativeArray<SFiniteLightBound> lightBounds
	{
		 get { } //Length: 11
	}

	public int lightBoundsCount
	{
		 get { } //Length: 4
	}

	public NativeArray<LightData> lights
	{
		 get { } //Length: 11
	}

	public int lightsCount
	{
		 get { } //Length: 4
	}

	public NativeArray<LightsPerView> lightsPerView
	{
		 get { } //Length: 11
	}

	public int lightsPerViewCount
	{
		 get { } //Length: 4
	}

	public NativeArray<LightVolumeData> lightVolumes
	{
		 get { } //Length: 11
	}

	public int punctualLightCount
	{
		 get { } //Length: 69
	}

	public int screenSpaceShadowChannelSlot
	{
		 get { } //Length: 7
	}

	public int screenSpaceShadowIndex
	{
		 get { } //Length: 7
	}

	public HDGpuLightsBuilder() { }

	public void AddLightBounds(int viewId, in SFiniteLightBound lightBound, in LightVolumeData volumeData) { }

	private void AllocateLightData(int lightCount, int directionalLightCount) { }

	public void Build(CommandBuffer cmd, HDCamera hdCamera, in CullingResults cullingResult, HDProcessedVisibleLightsBuilder visibleLights, HDLightRenderDatabase lightEntities, in HDShadowInitParameters shadowInitParams, DebugDisplaySettings debugDisplaySettings) { }

	private void CalculateAllLightDataTextureInfo(CommandBuffer cmd, HDCamera hdCamera, in CullingResults cullResults, HDProcessedVisibleLightsBuilder visibleLights, HDLightRenderDatabase lightEntities, HDShadowSettings hdShadowSettings, in HDShadowInitParameters shadowInitParams, DebugDisplaySettings debugDisplaySettings) { }

	private void CalculateDirectionalLightDataTextureInfo(ref DirectionalLightData lightData, CommandBuffer cmd, in VisibleLight light, in Light lightComponent, in HDAdditionalLightData additionalLightData, HDCamera hdCamera, ShadowMapFlags shadowFlags, int lightDataIndex, int shadowIndex) { }

	private void CalculateLightDataTextureInfo(ref LightData lightData, CommandBuffer cmd, in Light lightComponent, HDAdditionalLightData additionalLightData, in HDShadowInitParameters shadowInitParams, in HDCamera hdCamera, BoolScalableSetting contactShadowScalableSetting, HDLightType lightType, ShadowMapFlags shadowFlags, bool rayTracingEnabled, int lightDataIndex, int shadowIndex) { }

	public void Cleanup() { }

	public void CompleteGpuLightDataJob() { }

	private bool EnoughScreenSpaceShadowSlots(GPULightType gpuLightType, int screenSpaceChannelSlot) { }

	public int get_allLightBoundsCount() { }

	public int get_areaLightCount() { }

	public int get_boundsEyeDataOffset() { }

	public int get_contactShadowIndex() { }

	public ScreenSpaceShadowData[] get_currentScreenSpaceShadowData() { }

	public int get_currentShadowSortedSunLightIndex() { }

	public DirectionalLightData get_currentSunLightDirectionalLightData() { }

	public ShadowMapFlags get_currentSunShadowMapFlags() { }

	public int get_debugSelectedLightShadowCount() { }

	public int get_debugSelectedLightShadowIndex() { }

	public int get_directionalLightCount() { }

	public NativeArray<DirectionalLightData> get_directionalLights() { }

	public NativeArray<SFiniteLightBound> get_lightBounds() { }

	public int get_lightBoundsCount() { }

	public NativeArray<LightData> get_lights() { }

	public int get_lightsCount() { }

	public NativeArray<LightsPerView> get_lightsPerView() { }

	public int get_lightsPerViewCount() { }

	public NativeArray<LightVolumeData> get_lightVolumes() { }

	public int get_punctualLightCount() { }

	public int get_screenSpaceShadowChannelSlot() { }

	public int get_screenSpaceShadowIndex() { }

	private void GetContactShadowMask(HDAdditionalLightData hdAdditionalLightData, BoolScalableSetting contactShadowEnabled, HDCamera hdCamera, ref int contactShadowMask, ref float rayTracingShadowFlag) { }

	public void Initialize(HDRenderPipelineAsset asset, HDShadowManager shadowManager, LightLoopTextureCaches textureCaches) { }

	public void NewFrame(HDCamera hdCamera, int maxLightCount) { }

	public static uint PackLightSortKey(LightCategory lightCategory, GPULightType gpuLightType, LightVolumeType lightVolumeType, int lightIndex) { }

	public void ProcessLightDataShadowIndex(CommandBuffer cmd, in HDShadowInitParameters shadowInitParams, HDLightType lightType, Light lightComponent, HDAdditionalLightData additionalLightData, int shadowIndex, ref LightData lightData) { }

	public void StartCreateGpuLightDataJob(HDCamera hdCamera, in CullingResults cullingResult, HDShadowSettings hdShadowSettings, HDProcessedVisibleLightsBuilder visibleLights, HDLightRenderDatabase lightEntities) { }

	public static void UnpackLightSortKey(uint sortKey, out LightCategory lightCategory, out GPULightType gpuLightType, out LightVolumeType lightVolumeType, out int lightIndex) { }

}

