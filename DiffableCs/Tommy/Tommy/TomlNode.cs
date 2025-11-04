namespace Tommy;

[DefaultMember("Item")]
public abstract class TomlNode : IEnumerable
{
	[CompilerGenerated]
	private sealed class <get_Children>d__55 : IEnumerable<TomlNode>, IEnumerable, IEnumerator<TomlNode>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private TomlNode <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20

		private override TomlNode System.Collections.Generic.IEnumerator<Tommy.TomlNode>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <get_Children>d__55(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<TomlNode> System.Collections.Generic.IEnumerable<Tommy.TomlNode>.GetEnumerator() { }

		[DebuggerHidden]
		private override TomlNode System.Collections.Generic.IEnumerator<Tommy.TomlNode>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <get_Keys>d__57 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20

		private override string System.Collections.Generic.IEnumerator<System.String>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <get_Keys>d__57(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<String> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private readonly bool <HasValue>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsArray>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private readonly bool <IsTable>k__BackingField; //Field offset: 0x12
	[CompilerGenerated]
	private readonly bool <IsString>k__BackingField; //Field offset: 0x13
	[CompilerGenerated]
	private readonly bool <IsInteger>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly bool <IsFloat>k__BackingField; //Field offset: 0x15
	[CompilerGenerated]
	private readonly bool <IsDateTime>k__BackingField; //Field offset: 0x16
	[CompilerGenerated]
	private readonly bool <IsBoolean>k__BackingField; //Field offset: 0x17
	[CompilerGenerated]
	private string <Comment>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <CollapseLevel>k__BackingField; //Field offset: 0x20

	public override TomlArray AsArray
	{
		 get { } //Length: 126
	}

	public override TomlBoolean AsBoolean
	{
		 get { } //Length: 126
	}

	public override TomlDateTime AsDateTime
	{
		 get { } //Length: 126
	}

	public override TomlFloat AsFloat
	{
		 get { } //Length: 126
	}

	public override TomlInteger AsInteger
	{
		 get { } //Length: 126
	}

	public override TomlString AsString
	{
		 get { } //Length: 126
	}

	public override TomlTable AsTable
	{
		 get { } //Length: 126
	}

	public override IEnumerable<TomlNode> Children
	{
		[IteratorStateMachine(typeof(<get_Children>d__55))]
		 get { } //Length: 80
	}

	public override int ChildrenCount
	{
		 get { } //Length: 3
	}

	public override int CollapseLevel
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override string Comment
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override bool HasValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool IsArray
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool IsBoolean
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool IsDateTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool IsFloat
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool IsInteger
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool IsString
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool IsTable
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override TomlNode Item
	{
		 get { } //Length: 3
		 set { } //Length: 3
	}

	public override TomlNode Item
	{
		 get { } //Length: 3
		 set { } //Length: 3
	}

	public override IEnumerable<String> Keys
	{
		[IteratorStateMachine(typeof(<get_Keys>d__57))]
		 get { } //Length: 80
	}

	protected TomlNode() { }

	public override void Add(TomlNode node) { }

	public override void Add(string key, TomlNode node) { }

	public override void AddRange(IEnumerable<TomlNode> nodes) { }

	public override void Delete(int index) { }

	public override void Delete(string key) { }

	public override void Delete(TomlNode node) { }

	public override TomlArray get_AsArray() { }

	public override TomlBoolean get_AsBoolean() { }

	public override TomlDateTime get_AsDateTime() { }

	public override TomlFloat get_AsFloat() { }

	public override TomlInteger get_AsInteger() { }

	public override TomlString get_AsString() { }

	public override TomlTable get_AsTable() { }

	[IteratorStateMachine(typeof(<get_Children>d__55))]
	public override IEnumerable<TomlNode> get_Children() { }

	public override int get_ChildrenCount() { }

	[CompilerGenerated]
	public override int get_CollapseLevel() { }

	[CompilerGenerated]
	public override string get_Comment() { }

	[CompilerGenerated]
	public override bool get_HasValue() { }

	[CompilerGenerated]
	public override bool get_IsArray() { }

	[CompilerGenerated]
	public override bool get_IsBoolean() { }

	[CompilerGenerated]
	public override bool get_IsDateTime() { }

	[CompilerGenerated]
	public override bool get_IsFloat() { }

	[CompilerGenerated]
	public override bool get_IsInteger() { }

	[CompilerGenerated]
	public override bool get_IsString() { }

	[CompilerGenerated]
	public override bool get_IsTable() { }

	public override TomlNode get_Item(string key) { }

	public override TomlNode get_Item(int index) { }

	[IteratorStateMachine(typeof(<get_Keys>d__57))]
	public override IEnumerable<String> get_Keys() { }

	public override IEnumerator GetEnumerator() { }

	public override bool HasItemAt(int index) { }

	public override bool HasKey(string key) { }

	public static bool op_Implicit(TomlNode value) { }

	public static double op_Implicit(TomlNode value) { }

	public static float op_Implicit(TomlNode value) { }

	public static long op_Implicit(TomlNode value) { }

	public static int op_Implicit(TomlNode value) { }

	public static string op_Implicit(TomlNode value) { }

	public static TomlNode op_Implicit(TomlNode[] nodes) { }

	public static TomlNode op_Implicit(DateTime value) { }

	public static TomlNode op_Implicit(double value) { }

	public static TomlNode op_Implicit(float value) { }

	public static TomlNode op_Implicit(bool value) { }

	public static TomlNode op_Implicit(string value) { }

	public static DateTime op_Implicit(TomlNode value) { }

	public static TomlNode op_Implicit(long value) { }

	[CompilerGenerated]
	public override void set_CollapseLevel(int value) { }

	[CompilerGenerated]
	public override void set_Comment(string value) { }

	public override void set_Item(string key, TomlNode value) { }

	public override void set_Item(int index, TomlNode value) { }

	public override string ToInlineToml() { }

	public override bool TryGetNode(string key, out TomlNode node) { }

	public override void WriteTo(TextWriter tw, string name = null) { }

}

