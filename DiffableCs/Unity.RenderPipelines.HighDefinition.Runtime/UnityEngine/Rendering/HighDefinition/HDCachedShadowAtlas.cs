namespace UnityEngine.Rendering.HighDefinition;

internal class HDCachedShadowAtlas : HDShadowAtlas
{
	private struct CachedShadowRecord
	{
		internal int shadowIndex; //Field offset: 0x0
		internal int viewportSize; //Field offset: 0x4
		internal Vector4 offsetInAtlas; //Field offset: 0x8
		internal bool rendersOnPlacement; //Field offset: 0x18

	}

	private struct CachedTransform
	{
		internal Vector3 position; //Field offset: 0x0
		internal Vector3 angles; //Field offset: 0xC

	}

	private enum SlotValue
	{
		Free = 0,
		Occupied = 1,
		TempOccupied = 2,
	}

	private static int s_InitialCapacity; //Field offset: 0x0
	private const int m_MaxShadowsPerLight = 6; //Field offset: 0x0
	private int m_NextLightID; //Field offset: 0xA0
	private bool m_CanTryPlacement; //Field offset: 0xA4
	private int m_AtlasResolutionInSlots; //Field offset: 0xA8
	private bool m_NeedOptimalPacking; //Field offset: 0xAC
	private List<SlotValue> m_AtlasSlots; //Field offset: 0xB0
	private Dictionary<Int32, CachedShadowRecord> m_PlacedShadows; //Field offset: 0xB8
	private Dictionary<Int32, CachedShadowRecord> m_ShadowsPendingRendering; //Field offset: 0xC0
	private Dictionary<Int32, Int32> m_ShadowsWithValidData; //Field offset: 0xC8
	private Dictionary<Int32, HDAdditionalLightData> m_RegisteredLightDataPendingPlacement; //Field offset: 0xD0
	private Dictionary<Int32, CachedShadowRecord> m_RecordsPendingPlacement; //Field offset: 0xD8
	private Dictionary<Int32, CachedTransform> m_TransformCaches; //Field offset: 0xE0
	private List<CachedShadowRecord> m_TempListForPlacement; //Field offset: 0xE8
	private ShadowMapType m_ShadowType; //Field offset: 0xF0

	private static HDCachedShadowAtlas() { }

	public HDCachedShadowAtlas(ShadowMapType type) { }

	private void AddLightListToRecordList(Dictionary<Int32, HDAdditionalLightData> lightList, HDShadowInitParameters initParams, ref List<CachedShadowRecord>& recordList) { }

	internal void AssignOffsetsInAtlas(HDShadowInitParameters initParameters) { }

	private bool CheckSlotAvailability(int x, int y, int numEntries) { }

	internal void DefragmentAtlasAndReRender(HDShadowInitParameters initParams) { }

	internal void EvictLight(HDAdditionalLightData lightData) { }

	private void FillEntries(int x, int y, int numEntries) { }

	internal bool FindSlotInAtlas(int resolution, bool tempFill, out int x, out int y) { }

	internal bool FindSlotInAtlas(int resolution, out int x, out int y) { }

	internal void FreeTempFilled(int x, int y, int resolution) { }

	internal bool FullLightShadowHasRenderedAtLeastOnce(HDAdditionalLightData lightData) { }

	internal int GetNextLightIdentifier() { }

	internal bool GetSlotInAtlas(int resolution, out int x, out int y) { }

	public virtual void InitAtlas(HDShadowAtlasInitParameters atlasInitParams) { }

	private void InsertionSort(ref List<CachedShadowRecord>& list, int startIndex, int lastIndex) { }

	private bool IsEntryEmpty(int x, int y) { }

	private bool IsEntryFull(int x, int y) { }

	private bool IsEntryTempOccupied(int x, int y) { }

	internal bool LightIsPendingPlacement(HDAdditionalLightData lightData) { }

	internal bool LightIsPlaced(HDAdditionalLightData lightData) { }

	internal void MarkAsRendered(int shadowIdx) { }

	private void MarkEntries(int x, int y, int numEntries, SlotValue value) { }

	internal bool NeedRenderingDueToTransformChange(HDAdditionalLightData lightData, HDLightType lightType) { }

	private void PerformPlacement() { }

	private bool PlaceMultipleShadows(int startIdx, int numberOfShadows) { }

	internal void RegisterLight(HDAdditionalLightData lightData) { }

	internal void RegisterTransformCacheSlot(HDAdditionalLightData lightData) { }

	internal void RemoveTransformFromCache(HDAdditionalLightData lightData) { }

	internal void ScheduleShadowUpdate(int shadowIdx) { }

	internal void ScheduleShadowUpdate(HDAdditionalLightData lightData) { }

	internal bool ShadowHasRenderedAtLeastOnce(int shadowIdx) { }

	internal bool ShadowIsPendingRendering(int shadowIdx) { }

	internal void UpdateResolutionRequest(ref HDShadowResolutionRequest request, int shadowIdx) { }

}

