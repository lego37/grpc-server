namespace Doozy.Runtime.Common.Extensions;

[Extension]
public static class StringExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, Char, String> <>9__31_0; //Field offset: 0x8
		public static Converter<String, Byte> <>9__39_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal byte <Decrypt>b__39_0(string s) { }

		internal string <Replace>b__31_0(string current, char c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		public Char[] chars; //Field offset: 0x10
		public Func<Char, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass32_0() { }

		internal bool <RemoveChars>b__0(char c) { }

	}


	[Extension]
	public static string AppendPrefixIfMissing(string target, string prefix, bool ignoreCase = true) { }

	[Extension]
	public static string AppendSuffixIfMissing(string target, string suffix, bool ignoreCase = true) { }

	[Extension]
	public static string Capitalize(string target) { }

	[Extension]
	public static string ConvertWhitespacesToSingleSpaces(string target) { }

	[Extension]
	public static int CountOccurrences(string target, string stringToMatch) { }

	[Extension]
	public static string Decrypt(string target, string key) { }

	[Extension]
	public static bool DoesNotEndWith(string target, string suffix) { }

	[Extension]
	public static bool DoesNotStartWith(string target, string prefix) { }

	[Extension]
	public static string Encrypt(string target, string key) { }

	[Extension]
	public static bool EndsWithIgnoreCase(string target, string suffix) { }

	[Extension]
	public static string FirstCharacter(string target) { }

	[Extension]
	public static int GetByteSize(string target, Encoding encoding) { }

	public static Nullable<Int32> GetLength(string target) { }

	[Extension]
	public static bool IsAlpha(string target) { }

	[Extension]
	public static bool IsAlphaNumeric(string target) { }

	[Extension]
	public static bool IsEmailAddress(string target) { }

	[Extension]
	public static bool IsLength(string target, int minCharLength, int maxCharLength) { }

	[Extension]
	public static bool IsMaxLength(string target, int maxCharLength) { }

	[Extension]
	public static bool IsMinLength(string target, int minCharLength) { }

	[Extension]
	public static bool IsNull(string target) { }

	[Extension]
	public static bool IsNullOrEmpty(string target) { }

	[Extension]
	public static string LastCharacter(string target) { }

	[Extension]
	public static string Left(string target, int length) { }

	[Extension]
	public static string LeftOf(string target, char c) { }

	[Extension]
	public static string RemoveAllEmptyLines(string target) { }

	[Extension]
	public static string RemoveAllSpecialCharacters(string target) { }

	[Extension]
	public static string RemoveChars(string target, Char[] chars) { }

	[Extension]
	public static string RemoveFirst(string target, int numberOfCharactersToRemove) { }

	[Extension]
	public static string RemoveFirstCharacter(string target) { }

	[Extension]
	public static string RemoveLast(string target, int numberOfCharactersToRemove) { }

	[Extension]
	public static string RemoveLastCharacter(string target) { }

	[Extension]
	public static string RemovePrefix(string target, string prefix, bool ignoreCase = true) { }

	[Extension]
	public static string RemoveSuffix(string target, string suffix, bool ignoreCase = true) { }

	[Extension]
	public static string RemoveWhitespaces(string target) { }

	[Extension]
	public static string Replace(string target, Char[] chars) { }

	[Extension]
	public static string ReplaceLineFeeds(string target) { }

	[Extension]
	public static string Reverse(string target) { }

	[Extension]
	public static string ReverseSlash(string target, int direction) { }

	[Extension]
	public static string Right(string target, int length) { }

	[Extension]
	public static string RightOf(string target, char c) { }

	[Extension]
	public static bool StartsWithIgnoreCase(string target, string prefix) { }

}

