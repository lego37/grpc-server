namespace Doozy.Runtime.UIManager.ScriptableObjects.Internal;

public abstract class PrefabLinkDatabase : SingletonRuntimeScriptableObject<Tdatabase>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<Tdatabase, TprefabLink> <>9; //Field offset: 0x0
		public static Func<TprefabLink, String> <>9__7_0; //Field offset: 0x0
		public static Comparison<TprefabLink> <>9__19_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal string <GetAllNames>b__7_0(TprefabLink link) { }

		internal int <Sort>b__19_0(TprefabLink x, TprefabLink y) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public GameObject prefab; //Field offset: 0x0

		public <>c__DisplayClass10_0() { }

		internal bool <Contains>b__0(TprefabLink x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public string prefabName; //Field offset: 0x0

		public <>c__DisplayClass9_0() { }

		internal bool <Contains>b__0(TprefabLink x) { }

	}

	[SerializeField]
	private List<TprefabLink> Database; //Field offset: 0x0

	public List<TprefabLink> database
	{
		 get { } //Length: 5
	}

	public abstract string databaseName
	{
		 get { } //Length: 0
	}

	public abstract string defaultLinkName
	{
		 get { } //Length: 0
	}

	protected PrefabLinkDatabase`2() { }

	public bool Add(TprefabLink link) { }

	public bool Contains(GameObject prefab) { }

	public bool Contains(TprefabLink link) { }

	public bool Contains(string prefabName) { }

	public bool Delete(TprefabLink link) { }

	public List<TprefabLink> get_database() { }

	public abstract string get_databaseName() { }

	public abstract string get_defaultLinkName() { }

	public List<String> GetAllNames() { }

	public GameObject GetPrefab(string tooltipName) { }

	public void RefreshDatabase(bool saveAssets = true, bool refreshAssetDatabase = false) { }

	public bool Remove(TprefabLink link) { }

	public bool Remove(GameObject prefab) { }

	public bool Remove(string prefabName) { }

	public Tdatabase Save() { }

	public Tdatabase SaveAndRefresh() { }

	public Tdatabase Sort() { }

	public Tdatabase Validate() { }

}

