namespace Sinbad;

public static class CsvUtil
{
	[CompilerGenerated]
	private sealed class <EnumerateCsvLine>d__15 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string line; //Field offset: 0x28
		public string <>3__line; //Field offset: 0x30
		private IEnumerator <>7__wrap1; //Field offset: 0x38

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
		public <EnumerateCsvLine>d__15(int <>1__state) { }

		private void <>m__Finally1() { }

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

	private static Char[] quotedChars; //Field offset: 0x0

	private static CsvUtil() { }

	[IteratorStateMachine(typeof(<EnumerateCsvLine>d__15))]
	private static IEnumerable<String> EnumerateCsvLine(string line) { }

	public static void LoadObject(string filename, ref T destObject) { }

	public static void LoadObject(TextReader rdr, ref T destObject) { }

	public static List<T> LoadObjects(string filename, bool strict = true) { }

	public static List<T> LoadObjects(TextReader rdr, bool strict = true) { }

	private static Dictionary<String, Int32> ParseHeader(string header) { }

	private static bool ParseLineToObject(string line, Dictionary<String, Int32> fieldDefs, FieldInfo[] fi, PropertyInfo[] pi, object destObject, bool strict) { }

	private static object ParseString(string strValue, Type t) { }

	private static string RemoveSpaces(string strValue) { }

	public static void SaveObject(T obj, TextWriter w) { }

	public static void SaveObject(T obj, string filename) { }

	public static void SaveObjects(IEnumerable<T> objs, string filename) { }

	public static void SaveObjects(IEnumerable<T> objs, TextWriter w) { }

	private static bool SetField(string fieldName, string val, FieldInfo[] fi, PropertyInfo[] pi, object destObject) { }

	private static void WriteHeader(FieldInfo[] fi, TextWriter w) { }

	private static void WriteObjectToLine(T obj, FieldInfo[] fi, TextWriter w) { }

}

