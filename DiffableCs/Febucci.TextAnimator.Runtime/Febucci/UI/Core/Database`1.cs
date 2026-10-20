namespace Febucci.UI.Core;

[DefaultMember("Item")]
public class Database : ScriptableObject
{
	private bool built; //Field offset: 0x0
	[SerializeField]
	private List<T> data; //Field offset: 0x0
	private Dictionary<String, T> dictionary; //Field offset: 0x0

	public List<T> Data
	{
		 get { } //Length: 5
	}

	public T Item
	{
		 get { } //Length: 99
	}

	public Database`1() { }

	public void Add(T element) { }

	public void BuildOnce() { }

	public bool ContainsKey(string key) { }

	public void DestroyImmediate(bool databaseOnly = false) { }

	public void ForceBuildRefresh() { }

	public List<T> get_Data() { }

	public T get_Item(string key) { }

	protected override void OnBuildOnce() { }

	private void OnEnable() { }

}

