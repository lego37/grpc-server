namespace UnityEngine.Rendering.HighDefinition;

internal class HDLightRenderDatabase
{
	private struct LightEntityInfo
	{
		public static readonly LightEntityInfo Invalid; //Field offset: 0x0
		public int dataIndex; //Field offset: 0x0
		public int lightInstanceID; //Field offset: 0x4

		public bool valid
		{
			 get { } //Length: 16
		}

		private static LightEntityInfo() { }

		public bool get_valid() { }

	}

	public static int InvalidDataIndex; //Field offset: 0x0
	private const int ArrayCapacity = 100; //Field offset: 0x0
	private static HDLightRenderDatabase s_Instance; //Field offset: 0x8
	private int m_Capacity; //Field offset: 0x10
	private int m_LightCount; //Field offset: 0x14
	private int m_AttachedGameObjects; //Field offset: 0x18
	private HDLightRenderEntity m_DefaultLightEntity; //Field offset: 0x1C
	private List<LightEntityInfo> m_LightEntities; //Field offset: 0x20
	private Queue<Int32> m_FreeIndices; //Field offset: 0x28
	private Dictionary<Int32, LightEntityInfo> m_LightsToEntityItem; //Field offset: 0x30
	private NativeArray<HDLightRenderData> m_LightData; //Field offset: 0x38
	private NativeArray<HDLightRenderEntity> m_OwnerEntity; //Field offset: 0x48
	private NativeArray<Boolean> m_AutoDestroy; //Field offset: 0x58
	private DynamicArray<GameObject> m_AOVGameObjects; //Field offset: 0x68
	private DynamicArray<HDAdditionalLightData> m_HDAdditionalLightData; //Field offset: 0x70

	public DynamicArray<GameObject> aovGameObjects
	{
		 get { } //Length: 5
	}

	public DynamicArray<HDAdditionalLightData> hdAdditionalLightData
	{
		 get { } //Length: 5
	}

	public static HDLightRenderDatabase instance
	{
		 get { } //Length: 301
	}

	public int lightCount
	{
		 get { } //Length: 4
	}

	public NativeArray<HDLightRenderData> lightData
	{
		 get { } //Length: 11
	}

	public NativeArray<HDLightRenderEntity> lightEntities
	{
		 get { } //Length: 11
	}

	private static HDLightRenderDatabase() { }

	public HDLightRenderDatabase() { }

	private LightEntityInfo AllocateEntityData() { }

	public void AttachGameObjectData(HDLightRenderEntity entity, int instanceID, HDAdditionalLightData additionalLightData, GameObject aovGameObject) { }

	public void Cleanup() { }

	public HDLightRenderEntity CreateEntity(bool autoDestroy) { }

	private void DeleteArrays() { }

	public void DestroyEntity(HDLightRenderEntity lightEntity) { }

	public HDLightRenderData EditLightDataAsRef(in HDLightRenderEntity entity) { }

	public HDLightRenderData EditLightDataAsRef(int dataIndex) { }

	protected virtual void Finalize() { }

	public int FindEntityDataIndex(in Light light) { }

	public int FindEntityDataIndex(in VisibleLight visibleLight) { }

	public DynamicArray<GameObject> get_aovGameObjects() { }

	public DynamicArray<HDAdditionalLightData> get_hdAdditionalLightData() { }

	public static HDLightRenderDatabase get_instance() { }

	public int get_lightCount() { }

	public NativeArray<HDLightRenderData> get_lightData() { }

	public NativeArray<HDLightRenderEntity> get_lightEntities() { }

	public HDLightRenderEntity GetDefaultLightEntity() { }

	private LightEntityInfo GetEntityData(HDLightRenderEntity entity) { }

	public int GetEntityDataIndex(HDLightRenderEntity entity) { }

	public HDLightRenderData GetLightDataAsRef(int dataIndex) { }

	public HDLightRenderData GetLightDataAsRef(in HDLightRenderEntity entity) { }

	public bool IsValid(HDLightRenderEntity entity) { }

	private void RemoveAtSwapBackArrays(int removeIndexAt) { }

	private void ResizeArrays() { }

}

