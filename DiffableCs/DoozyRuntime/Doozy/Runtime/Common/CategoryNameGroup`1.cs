namespace Doozy.Runtime.Common;

public class CategoryNameGroup
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Func<T, String> <>9__25_0; //Field offset: 0x0
		public static Func<T, String> <>9__25_1; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal string <CleanDatabase>b__25_0(T data) { }

		internal string <CleanDatabase>b__25_1(T data) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public string oldCategory; //Field offset: 0x0

		public <>c__DisplayClass13_0() { }

		internal bool <RenameCategory>b__0(T data) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public string category; //Field offset: 0x0
		public string name; //Field offset: 0x0

		public <>c__DisplayClass17_0() { }

		internal bool <ContainsName>b__0(T data) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public string category; //Field offset: 0x0
		public string name; //Field offset: 0x0

		public <>c__DisplayClass22_0() { }

		internal bool <Get>b__0(T data) { }

		internal bool <Get>b__1(T data) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public string category; //Field offset: 0x0
		public Func<T, Boolean> <>9__0; //Field offset: 0x0

		public <>c__DisplayClass23_0() { }

		internal bool <GetNames>b__0(T data) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public string category; //Field offset: 0x0

		public <>c__DisplayClass9_0() { }

		internal bool <ContainsCategory>b__0(T data) { }

	}

	[SerializeField]
	private List<T> Items; //Field offset: 0x0

	public static string defaultCategory
	{
		 get { } //Length: 49
	}

	public static string defaultName
	{
		 get { } //Length: 49
	}

	public bool isEmpty
	{
		 get { } //Length: 563
	}

	public List<T> items
	{
		 get { } //Length: 313
	}

	public CategoryNameGroup`1() { }

	public bool AddCategory(string category) { }

	public bool AddName(string category, string name) { }

	public ValueTuple<Boolean, String> CanAddCategory(string category) { }

	public ValueTuple<Boolean, String> CanAddName(string category, string name) { }

	public ValueTuple<Boolean, String> CanRemoveCategory(string category) { }

	public ValueTuple<Boolean, String> CanRemoveName(string category, string name) { }

	public ValueTuple<Boolean, String> CanRenameCategory(string oldCategory, string newCategory) { }

	public void CleanDatabase() { }

	public static string CleanString(string value, bool removeWhitespaces = true, bool removeSpecialCharacters = true) { }

	public void ClearDatabase() { }

	public bool ContainsCategory(string category) { }

	public bool ContainsName(string category, string name) { }

	public T Get(string category, string name) { }

	public static string get_defaultCategory() { }

	public static string get_defaultName() { }

	public bool get_isEmpty() { }

	public List<T> get_items() { }

	public IEnumerable<String> GetCategories() { }

	public IEnumerable<String> GetNames(string category) { }

	public bool RemoveCategory(string category) { }

	public bool RemoveName(string category, string name) { }

	public bool RenameCategory(string oldCategory, string newCategory) { }

}

