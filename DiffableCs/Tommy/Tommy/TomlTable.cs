namespace Tommy;

[DefaultMember("Item")]
public class TomlTable : TomlNode
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, TomlNode>, TomlNode> <>9__19_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, TomlNode>, String> <>9__21_0; //Field offset: 0x10
		public static Func<KeyValuePair`2<String, TomlNode>, String> <>9__27_1; //Field offset: 0x18
		public static Func<KeyValuePair`2<String, TomlNode>, String> <>9__27_2; //Field offset: 0x20
		public static Func<KeyValuePair`2<String, TomlNode>, Boolean> <>9__29_0; //Field offset: 0x28
		public static Func<KeyValuePair`2<String, TomlNode>, Boolean> <>9__29_1; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal TomlNode <get_Children>b__19_0(KeyValuePair<String, TomlNode> kv) { }

		internal string <get_Keys>b__21_0(KeyValuePair<String, TomlNode> kv) { }

		internal string <ToString>b__27_1(KeyValuePair<String, TomlNode> n) { }

		internal string <ToString>b__27_2(KeyValuePair<String, TomlNode> n) { }

		internal bool <WriteTo>b__29_0(KeyValuePair<String, TomlNode> n) { }

		internal bool <WriteTo>b__29_1(KeyValuePair<String, TomlNode> n) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public TomlNode node; //Field offset: 0x10

		public <>c__DisplayClass25_0() { }

		internal bool <Delete>b__0(KeyValuePair<String, TomlNode> kv) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public HashSet<String> nonCollapsible; //Field offset: 0x10

		public <>c__DisplayClass27_0() { }

		internal bool <ToString>b__0(KeyValuePair<String, TomlNode> n) { }

	}

	private Dictionary<String, TomlNode> children; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <HasValue>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly bool <IsTable>k__BackingField; //Field offset: 0x31
	[CompilerGenerated]
	private bool <IsInline>k__BackingField; //Field offset: 0x32

	public virtual IEnumerable<TomlNode> Children
	{
		 get { } //Length: 370
	}

	public virtual int ChildrenCount
	{
		 get { } //Length: 77
	}

	public virtual bool HasValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsInline
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public virtual bool IsTable
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public virtual TomlNode Item
	{
		 get { } //Length: 348
		 set { } //Length: 140
	}

	public virtual IEnumerable<String> Keys
	{
		 get { } //Length: 370
	}

	public Dictionary<String, TomlNode> RawTable
	{
		 get { } //Length: 191
	}

	public TomlTable() { }

	public virtual void Add(string key, TomlNode node) { }

	private Dictionary<String, TomlNode> CollectCollapsedItems(out HashSet<String>& nonCollapsibleItems, string prefix = "", Dictionary<String, TomlNode> nodes = null, int level = 0) { }

	public virtual void Delete(string key) { }

	public virtual void Delete(TomlNode node) { }

	public virtual IEnumerable<TomlNode> get_Children() { }

	public virtual int get_ChildrenCount() { }

	[CompilerGenerated]
	public virtual bool get_HasValue() { }

	[CompilerGenerated]
	public bool get_IsInline() { }

	[CompilerGenerated]
	public virtual bool get_IsTable() { }

	public virtual TomlNode get_Item(string key) { }

	public virtual IEnumerable<String> get_Keys() { }

	public Dictionary<String, TomlNode> get_RawTable() { }

	public virtual bool HasKey(string key) { }

	[CompilerGenerated]
	public void set_IsInline(bool value) { }

	public virtual void set_Item(string key, TomlNode value) { }

	public virtual string ToString() { }

	public virtual bool TryGetNode(string key, out TomlNode node) { }

	public virtual void WriteTo(TextWriter tw, string name = null) { }

}

