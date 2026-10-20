namespace Tommy;

[DefaultMember("Item")]
public class TomlArray : TomlNode
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<TomlNode, String> <>9__24_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <ToString>b__24_0(TomlNode n) { }

	}

	private List<TomlNode> values; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <HasValue>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly bool <IsArray>k__BackingField; //Field offset: 0x31
	[CompilerGenerated]
	private bool <IsTableArray>k__BackingField; //Field offset: 0x32

	public virtual IEnumerable<TomlNode> Children
	{
		 get { } //Length: 57
	}

	public virtual int ChildrenCount
	{
		 get { } //Length: 71
	}

	public virtual bool HasValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public virtual bool IsArray
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsTableArray
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public virtual TomlNode Item
	{
		 get { } //Length: 321
		 set { } //Length: 222
	}

	public List<TomlNode> RawArray
	{
		 get { } //Length: 191
	}

	public TomlArray() { }

	public virtual void Add(TomlNode node) { }

	public virtual void AddRange(IEnumerable<TomlNode> nodes) { }

	public virtual void Delete(TomlNode node) { }

	public virtual void Delete(int index) { }

	public virtual IEnumerable<TomlNode> get_Children() { }

	public virtual int get_ChildrenCount() { }

	[CompilerGenerated]
	public virtual bool get_HasValue() { }

	[CompilerGenerated]
	public virtual bool get_IsArray() { }

	[CompilerGenerated]
	public bool get_IsTableArray() { }

	public virtual TomlNode get_Item(int index) { }

	public List<TomlNode> get_RawArray() { }

	[CompilerGenerated]
	public void set_IsTableArray(bool value) { }

	public virtual void set_Item(int index, TomlNode value) { }

	public virtual string ToString() { }

	public virtual void WriteTo(TextWriter tw, string name = null) { }

}

