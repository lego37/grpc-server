namespace Tommy.Serializer;

[Extension]
public static class TommySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SortNode, Int32> <>9__3_0; //Field offset: 0x8
		public static Func<SortNode, Int32> <>9__26_0; //Field offset: 0x10
		public static Func<String, Boolean> <>9__31_0; //Field offset: 0x18
		public static Func<String, Boolean> <>9__31_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <CreateGenericDictionary>b__31_0(string x) { }

		internal bool <CreateGenericDictionary>b__31_1(string x) { }

		internal int <SortNodes>b__26_0(SortNode n) { }

		internal int <ToTomlTable>b__3_0(SortNode l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public List<String> tableKeys; //Field offset: 0x0

		public <>c__DisplayClass2_0`1() { }

		internal bool <FromTomlFile>b__0(PropertyInfo x) { }

		internal bool <FromTomlFile>b__1(FieldInfo x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public TomlTable tomlDataTable; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal void <ToTomlTable>b__1(SortNode n) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public string key; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal bool <ProcessPropertiesFromFile>b__0(PropertyInfo x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public string key; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal bool <ProcessFieldsFromFile>b__0(FieldInfo x) { }

	}

	private static BindingFlags bindingFlags; //Field offset: 0x0
	private static readonly string formatter; //Field offset: 0x8

	private static TommySerializer() { }

	internal static object CreateGenericDictionary(TomlNode tableData, Type propertyType) { }

	internal static object CreateGenericList(TomlNode[] array, Type propertyType) { }

	private static TomlNode CreateTomlDictionary(TKey tKey, TValue tValue, IDictionary dictionary, Type property) { }

	private static double FloatConverter(Type type, object obj) { }

	public static T FromTomlFile(string path, MemoryStream memoryStream = null) { }

	[Extension]
	internal static T GetCustomAttribute(Type type) { }

	[Extension]
	internal static object GetFieldValue(object src, string fieldName) { }

	[Extension]
	private static string GetName(Type type) { }

	[Extension]
	internal static object GetNodeValue(TomlNode node, TypeCode typeCode) { }

	[Extension]
	internal static object GetPropertyValue(object src, string propName) { }

	[Extension]
	private static string GetRange(string s, int startIndex, char stopCharacter) { }

	[Extension]
	private static string GetRange(string s, char stopCharacter) { }

	[Extension]
	internal static TomlNode GetTomlNode(object obj, Type valueType = null) { }

	[Extension]
	internal static object GetValueByType(TomlNode node, Type propertyType) { }

	[Extension]
	internal static bool IsFloat(Type type) { }

	[Extension]
	internal static bool IsInteger(Type type) { }

	[Extension]
	internal static bool IsNumeric(Type type) { }

	internal static void ProcessFieldsFromFile(TomlNode tableData, List<String> tableKeys, FieldInfo[] fields, object dataClass) { }

	internal static void ProcessFieldsToFile(object data, FieldInfo[] fields, ref List<SortNode>& tomlData) { }

	internal static void ProcessPropertiesFromFile(TomlNode tableData, List<String> tableKeys, PropertyInfo[] properties, object dataClass) { }

	internal static void ProcessPropertiesToFile(object data, PropertyInfo[] properties, ref List<SortNode>& tomlData) { }

	internal static TomlTable ReadFromDisk(string path) { }

	internal static TomlTable ReadFromMemory(MemoryStream memoryStream) { }

	[Extension]
	internal static void SetFieldValue(object src, string fieldName, T propValue) { }

	[Extension]
	internal static void SetPropertyValue(object src, string propName, T propValue) { }

	[Extension]
	internal static List<SortNode> SortNodes(List<SortNode> tomlData, int maxSortInt) { }

	public static MemoryStream ToTomlFile(Object[] datas, string path, bool writeToMemory = false) { }

	public static MemoryStream ToTomlFile(object data, string path, bool writeToMemory = false) { }

	public static TomlTable ToTomlTable(Object[] datas) { }

	internal static void WriteToDisk(TomlTable tomlTable, string path) { }

	internal static MemoryStream WriteToMemory(TomlTable tomlTable) { }

}

