namespace Tommy;

[DefaultMember("Item")]
internal class TomlLazy : TomlNode
{
	private readonly TomlNode parent; //Field offset: 0x28
	private TomlNode replacement; //Field offset: 0x30

	public virtual TomlNode Item
	{
		 get { } //Length: 108
		 set { } //Length: 121
	}

	public virtual TomlNode Item
	{
		 get { } //Length: 110
		 set { } //Length: 123
	}

	public TomlLazy(TomlNode parent) { }

	[CompilerGenerated]
	private bool <Set>b__12_0(string s) { }

	[CompilerGenerated]
	private bool <Set>b__12_1(TomlNode child) { }

	public virtual void Add(TomlNode node) { }

	public virtual void Add(string key, TomlNode node) { }

	public virtual void AddRange(IEnumerable<TomlNode> nodes) { }

	public virtual TomlNode get_Item(int index) { }

	public virtual TomlNode get_Item(string key) { }

	private TomlNode Set() { }

	public virtual void set_Item(int index, TomlNode value) { }

	public virtual void set_Item(string key, TomlNode value) { }

}

