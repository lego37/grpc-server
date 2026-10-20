namespace Uncapped;

public class WaypointPool : Pool<GameObject>
{
	[CompilerGenerated]
	private IMaterialInstancePool <MaterialInstancePool>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private GameObject <WaypointObjPrefab>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <DebugName>k__BackingField; //Field offset: 0x58
	private Dictionary<GameObject, List`1<MeshRenderer>> _meshRendererMap; //Field offset: 0x60
	private Dictionary<GameObject, List`1<PoolObject`1<Material>>> _materialInstanceMap; //Field offset: 0x68
	private List<Material> _instancedMaterialsScratchPad; //Field offset: 0x70

	public string DebugName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public IMaterialInstancePool MaterialInstancePool
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public GameObject WaypointObjPrefab
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public WaypointPool() { }

	protected virtual GameObject CreatePooledItem() { }

	private void EnableRenderers(GameObject instance, bool enabled) { }

	[CompilerGenerated]
	public string get_DebugName() { }

	[CompilerGenerated]
	public IMaterialInstancePool get_MaterialInstancePool() { }

	[CompilerGenerated]
	public GameObject get_WaypointObjPrefab() { }

	public List<PoolObject`1<Material>> GetInstancedMaterials(PoolObject<GameObject> waypointObjInstance) { }

	public List<PoolObject`1<Material>> GetInstancedMaterials(GameObject waypointObjInstance) { }

	protected virtual void OnDestroyPoolObject(GameObject instance) { }

	protected virtual void OnReleasedToPool(GameObject instance) { }

	protected virtual void OnTakeFromPool(GameObject instance) { }

	[CompilerGenerated]
	public void set_DebugName(string value) { }

	[CompilerGenerated]
	public void set_MaterialInstancePool(IMaterialInstancePool value) { }

	[CompilerGenerated]
	public void set_WaypointObjPrefab(GameObject value) { }

}

