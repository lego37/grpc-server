namespace Tommy;

[Extension]
internal static class StringUtils
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Char, Boolean> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <AsKey>b__0_0(char c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public char toRemove; //Field offset: 0x10
		public Func<Char, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal bool <RemoveAll>b__0(char c) { }

	}


	[CompilerGenerated]
	internal static string <Escape>g__CodePoint|5_0(string txt, ref int i, char c) { }

	[CompilerGenerated]
	internal static string <Unescape>g__CodePoint|6_0(int next, string txt, ref int num, int size) { }

	[Extension]
	public static void AsComment(string self, TextWriter tw) { }

	[Extension]
	public static string AsKey(string key) { }

	[Extension]
	public static string Escape(string txt, bool escapeNewlines = true) { }

	[Extension]
	public static string Join(string self, IEnumerable<String> subItems) { }

	[Extension]
	public static string RemoveAll(string txt, char toRemove) { }

	public static bool TryParseDateTime(string s, String[] formats, DateTimeStyles styles, out DateTime dateTime, out int parsedFormat) { }

	[Extension]
	public static string Unescape(string txt) { }

}

