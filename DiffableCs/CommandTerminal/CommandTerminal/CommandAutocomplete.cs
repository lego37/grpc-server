namespace CommandTerminal;

public class CommandAutocomplete
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<String> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <Complete>b__6_0(string a, string b) { }

	}

	private List<String> known_words; //Field offset: 0x10
	private List<String> buffer; //Field offset: 0x18
	private bool _isKnownWordsDirty; //Field offset: 0x20
	private IReadOnlyList<String> _overrideKnownWords; //Field offset: 0x28

	public CommandAutocomplete() { }

	public String[] Complete(ref string text, ref int format_width) { }

	private string EatLastWord(ref string text) { }

	public void OverrideKnownWords(IReadOnlyList<String> words) { }

	private string PartialWord(String[] words) { }

	public void Register(string word) { }

}

