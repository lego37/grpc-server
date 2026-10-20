namespace Uncapped;

public class Variable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Variable, Boolean> <>9__32_0; //Field offset: 0x8
		public static Func<Variable, IDType> <>9__32_1; //Field offset: 0x10
		public static Func<Variable, Flags> <>9__32_2; //Field offset: 0x18
		public static Func<Variable, String> <>9__32_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <WriteToStringBuilder>b__32_0(Variable v) { }

		internal IDType <WriteToStringBuilder>b__32_1(Variable v) { }

		internal Flags <WriteToStringBuilder>b__32_2(Variable v) { }

		internal string <WriteToStringBuilder>b__32_3(Variable v) { }

	}

	[Flags]
	internal enum Flags
	{
		None = 0,
		SaveToEditor = 1,
		SaveToGame = 2,
		SaveFileOnChange = 4,
		RuntimeStatic = 8,
		ResetForFirstTimeReturningPlayer = 16,
	}

	private string _name; //Field offset: 0x10
	private Flags _flags; //Field offset: 0x18
	private IDType _defaultWriter; //Field offset: 0x1C
	private object _defaultVar; //Field offset: 0x20
	private object _var; //Field offset: 0x28
	private object _varToSave; //Field offset: 0x30
	[CompilerGenerated]
	private Action<Variable> OnChanged; //Field offset: 0x38

	public event Action<Variable> OnChanged
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public IDType DefaultWriter
	{
		 get { } //Length: 4
	}

	public bool IsArray
	{
		 get { } //Length: 131
	}

	public bool IsTable
	{
		 get { } //Length: 131
	}

	public string Name
	{
		 get { } //Length: 5
	}

	public Flags VarFlags
	{
		 get { } //Length: 4
	}

	public Variable(object invar, string name, Flags flags, IDType defaultWriter = 1) { }

	public Variable() { }

	[CompilerGenerated]
	public void add_OnChanged(Action<Variable> value) { }

	public bool AllTrue(Flags flags) { }

	public bool AnyTrue(Flags flags) { }

	public List<Variable> AsArray(bool persistent = false) { }

	public Dictionary<String, Variable> AsTable(bool persistent = false) { }

	public Variable Clone() { }

	public T Get(bool persistentValue = false) { }

	public IDType get_DefaultWriter() { }

	public bool get_IsArray() { }

	public bool get_IsTable() { }

	public string get_Name() { }

	public Flags get_VarFlags() { }

	public void MakePersistent() { }

	[CompilerGenerated]
	public void remove_OnChanged(Action<Variable> value) { }

	public void ResetToDefault(bool persistent = true, Flags requiredFlags = 0) { }

	public void Set(T v, bool persistent = true) { }

	public virtual string ToString() { }

	public object Value(bool persistentValue = false) { }

	public IndentableStringBuilder WriteToStringBuilder(IndentableStringBuilder str) { }

}

