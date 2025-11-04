namespace Doozy.Runtime.Common;

public abstract class PrefabLink : ScriptableObject
{
	[SerializeField]
	private string PrefabName; //Field offset: 0x18
	[SerializeField]
	private GameObject Prefab; //Field offset: 0x20

	public bool hasPrefab
	{
		 get { } //Length: 202
	}

	public bool hasPrefabName
	{
		 get { } //Length: 21
	}

	public GameObject prefab
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public string prefabName
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	protected PrefabLink(GameObject prefab, string prefabName = null) { }

	public bool get_hasPrefab() { }

	public bool get_hasPrefabName() { }

	public GameObject get_prefab() { }

	public string get_prefabName() { }

	protected void set_prefab(GameObject value) { }

	protected void set_prefabName(string value) { }

	public abstract void Validate() { }

}

