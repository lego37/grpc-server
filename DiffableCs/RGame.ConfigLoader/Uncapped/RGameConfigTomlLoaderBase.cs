namespace Uncapped;

public abstract class RGameConfigTomlLoaderBase : IReaderWriter
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public Dictionary<String, Variable> lookupVarsFlagged; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal bool <Save>b__0(string key) { }

	}

	public const string Root = "_root_"; //Field offset: 0x0
	public string Title; //Field offset: 0x10
	protected Variable _rootVar; //Field offset: 0x18

	public abstract IDType ID
	{
		 get { } //Length: 0
	}

	protected RGameConfigTomlLoaderBase() { }

	protected void Assign(Dictionary<String, Variable> dst, Dictionary<String, TomlNode> src, bool persistent) { }

	protected void BuildNodeForVariables(Variable src, string srcName, Func<String, Boolean> contains, bool persistent, out TomlNode node) { }

	public abstract IDType get_ID() { }

	public abstract string GetFileLocation() { }

	public override bool Load() { }

	public bool LoadInternal() { }

	protected TomlTable LoadTable(string filePath) { }

	private static bool Read(Variable dst, TomlNode src, bool persistent) { }

	public bool Save(string filePath, TomlTable rootNode) { }

	public override void Save(bool force = false) { }

	public void SaveNodeToLookup(TomlNode node, string name, Dictionary<String, TomlNode> lookup) { }

	public void SaveVarToLookup(Variable var, bool persistent, string name, Dictionary<String, Variable> lookup) { }

	public static bool SetValue(Variable dst, string valueString, bool persistent = true) { }

}

