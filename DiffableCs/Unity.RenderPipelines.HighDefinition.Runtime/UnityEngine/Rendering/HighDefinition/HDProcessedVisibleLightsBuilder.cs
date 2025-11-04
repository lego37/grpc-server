namespace UnityEngine.Rendering.HighDefinition;

internal class HDProcessedVisibleLightsBuilder
{
	private enum ProcessLightsCountSlots
	{
		ProcessedLights = 0,
		DirectionalLights = 1,
		PunctualLights = 2,
		AreaLightCounts = 3,
		ShadowLights = 4,
		BakedShadows = 5,
	}

	[BurstCompile]
	private struct ProcessVisibleLightJob : IJobParallelFor
	{
		[NativeDisableContainerSafetyRestriction]
		public NativeArray<HDLightRenderData> lightData; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<VisibleLight> visibleLights; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<Int32> visibleLightEntityDataIndices; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<LightBakingOutput> visibleLightBakingOutput; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<LightShadows> visibleLightShadows; //Field offset: 0x40
		[ReadOnly]
		public int totalLightCounts; //Field offset: 0x50
		[ReadOnly]
		public float3 cameraPosition; //Field offset: 0x54
		[ReadOnly]
		public int pixelCount; //Field offset: 0x60
		[ReadOnly]
		public bool enableAreaLights; //Field offset: 0x64
		[ReadOnly]
		public bool enableRayTracing; //Field offset: 0x65
		[ReadOnly]
		public bool showDirectionalLight; //Field offset: 0x66
		[ReadOnly]
		public bool showPunctualLight; //Field offset: 0x67
		[ReadOnly]
		public bool showAreaLight; //Field offset: 0x68
		[ReadOnly]
		public bool enableShadowMaps; //Field offset: 0x69
		[ReadOnly]
		public bool enableScreenSpaceShadows; //Field offset: 0x6A
		[ReadOnly]
		public int maxDirectionalLightsOnScreen; //Field offset: 0x6C
		[ReadOnly]
		public int maxPunctualLightsOnScreen; //Field offset: 0x70
		[ReadOnly]
		public int maxAreaLightsOnScreen; //Field offset: 0x74
		[ReadOnly]
		public DebugLightFilterMode debugFilterMode; //Field offset: 0x78
		[WriteOnly]
		public NativeArray<Int32> processedVisibleLightCountsPtr; //Field offset: 0x80
		[WriteOnly]
		public NativeArray<LightVolumeType> processedLightVolumeType; //Field offset: 0x90
		[WriteOnly]
		public NativeArray<HDProcessedVisibleLight> processedEntities; //Field offset: 0xA0
		[NativeDisableContainerSafetyRestriction]
		[WriteOnly]
		public NativeArray<UInt32> sortKeys; //Field offset: 0xB0
		[NativeDisableContainerSafetyRestriction]
		[WriteOnly]
		public NativeArray<Int32> shadowLightsDataIndices; //Field offset: 0xC0

		private int DecrementCounter(ProcessLightsCountSlots counterSlot) { }

		private ShadowMapFlags EvaluateShadowState(LightShadows shadows, HDLightType lightType, GPULightType gpuLightType, AreaLightShape areaLightShape, bool useScreenSpaceShadowsVal, bool useRayTracingShadowsVal, float shadowDimmerVal, float shadowFadeDistanceVal, float distanceToCamera, LightVolumeType lightVolumeType) { }

		public override void Execute(int index) { }

		private HDLightRenderData GetLightData(int dataIndex) { }

		private int IncrementCounter(ProcessLightsCountSlots counterSlot) { }

		private bool IncrementLightCounterAndTestLimit(LightCategory lightCategory, GPULightType gpuLightType) { }

		private int NextOutputIndex() { }

		private bool TrivialRejectLight(in VisibleLight light, int dataIndex) { }

	}

	[Flags]
	public enum ShadowMapFlags
	{
		None = 0,
		WillRenderShadowMap = 1,
		WillRenderScreenSpaceShadow = 2,
		WillRenderRayTracedShadow = 4,
	}

	private const int ArrayCapacity = 32; //Field offset: 0x0
	private NativeArray<Int32> m_ProcessVisibleLightCounts; //Field offset: 0x10
	private NativeArray<Int32> m_VisibleLightEntityDataIndices; //Field offset: 0x20
	private NativeArray<LightBakingOutput> m_VisibleLightBakingOutput; //Field offset: 0x30
	private NativeArray<LightShadowCasterMode> m_VisibleLightShadowCasterMode; //Field offset: 0x40
	private NativeArray<LightShadows> m_VisibleLightShadows; //Field offset: 0x50
	private NativeArray<LightVolumeType> m_ProcessedLightVolumeType; //Field offset: 0x60
	private NativeArray<HDProcessedVisibleLight> m_ProcessedEntities; //Field offset: 0x70
	private int m_Capacity; //Field offset: 0x80
	private int m_Size; //Field offset: 0x84
	private NativeArray<UInt32> m_SortKeys; //Field offset: 0x88
	private NativeArray<UInt32> m_SortSupportArray; //Field offset: 0x98
	private NativeArray<Int32> m_ShadowLightsDataIndices; //Field offset: 0xA8
	private JobHandle m_ProcessVisibleLightJobHandle; //Field offset: 0xB8

	public int bakedShadowsCount
	{
		 get { } //Length: 8
	}

	public NativeArray<HDProcessedVisibleLight> processedEntities
	{
		 get { } //Length: 11
	}

	public NativeArray<LightVolumeType> processedLightVolumeType
	{
		 get { } //Length: 11
	}

	public NativeArray<Int32> shadowLightsDataIndices
	{
		 get { } //Length: 14
	}

	public int sortedDirectionalLightCounts
	{
		 get { } //Length: 8
	}

	public int sortedLightCounts
	{
		 get { } //Length: 7
	}

	public int sortedNonDirectionalLightCounts
	{
		 get { } //Length: 12
	}

	public NativeArray<UInt32> sortKeys
	{
		 get { } //Length: 14
	}

	public NativeArray<UInt32> sortSupportArray
	{
		 get { } //Length: 14
	}

	public NativeArray<LightBakingOutput> visibleLightBakingOutput
	{
		 get { } //Length: 11
	}

	public NativeArray<Int32> visibleLightEntityDataIndices
	{
		 get { } //Length: 11
	}

	public NativeArray<LightShadowCasterMode> visibleLightShadowCasterMode
	{
		 get { } //Length: 11
	}

	public HDProcessedVisibleLightsBuilder() { }

	public void Build(HDCamera hdCamera, in CullingResults cullingResult, bool rayTracingState, HDShadowManager shadowManager, in HDShadowInitParameters inShadowInitParameters, in AOVRequestData aovRequestData, in GlobalLightLoopSettings lightLoopSettings, DebugDisplaySettings debugDisplaySettings) { }

	private void BuildVisibleLightEntities(in CullingResults cullResults) { }

	public void Cleanup() { }

	public void CompleteProcessVisibleLightJob() { }

	private void FilterVisibleLightsByAOV(AOVRequestData aovRequest) { }

	public int get_bakedShadowsCount() { }

	public NativeArray<HDProcessedVisibleLight> get_processedEntities() { }

	public NativeArray<LightVolumeType> get_processedLightVolumeType() { }

	public NativeArray<Int32> get_shadowLightsDataIndices() { }

	public int get_sortedDirectionalLightCounts() { }

	public int get_sortedLightCounts() { }

	public int get_sortedNonDirectionalLightCounts() { }

	public NativeArray<UInt32> get_sortKeys() { }

	public NativeArray<UInt32> get_sortSupportArray() { }

	public NativeArray<LightBakingOutput> get_visibleLightBakingOutput() { }

	public NativeArray<Int32> get_visibleLightEntityDataIndices() { }

	public NativeArray<LightShadowCasterMode> get_visibleLightShadowCasterMode() { }

	private void ProcessShadows(HDCamera hdCamera, HDShadowManager shadowManager, in HDShadowInitParameters inShadowInitParameters, in CullingResults cullResults) { }

	public void Reset() { }

	private void ResizeArrays(int newCapacity) { }

	private void SortLightKeys() { }

	public void StartProcessVisibleLightJob(HDCamera hdCamera, bool rayTracingState, NativeArray<VisibleLight> visibleLights, in GlobalLightLoopSettings lightLoopSettings, DebugDisplaySettings debugDisplaySettings) { }

}

