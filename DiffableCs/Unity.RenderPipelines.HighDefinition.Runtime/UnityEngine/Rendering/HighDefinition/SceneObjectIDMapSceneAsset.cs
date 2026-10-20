namespace UnityEngine.Rendering.HighDefinition;

internal class SceneObjectIDMapSceneAsset : MonoBehaviour, ISerializationCallbackReceiver
{
	private struct Entry
	{
		public int id; //Field offset: 0x0
		public int category; //Field offset: 0x4
		public GameObject gameObject; //Field offset: 0x8

	}

	internal const string k_GameObjectName = "SceneIDMap"; //Field offset: 0x0
	[SerializeField]
	private List<Entry> m_Entries; //Field offset: 0x20
	private Dictionary<GameObject, Int32> m_IndexByGameObject; //Field offset: 0x28
	private bool m_RebuildRequested; //Field offset: 0x30
	private bool m_CleanDestroyedGameObjectsRequested; //Field offset: 0x31

	public SceneObjectIDMapSceneAsset() { }

	private void BuildIndex() { }

	private void CleanDestroyedGameObjects() { }

	public void GetALLIDsFor(TCategory category, List<GameObject> outGameObjects, List<Int32> outIndices) { }

	private int Insert(GameObject gameObject, TCategory category) { }

	internal bool TryGetSceneIDFor(GameObject gameObject, out int index, out TCategory category) { }

	internal bool TryInsert(GameObject gameObject, TCategory category, out int index) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	private void Verify() { }

}

