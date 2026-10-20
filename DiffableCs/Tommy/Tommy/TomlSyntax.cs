namespace Tommy;

internal static class TomlSyntax
{
	public const string TRUE_VALUE = "true"; //Field offset: 0x0
	public const char INLINE_TABLE_START_SYMBOL = '\u7B'; //Field offset: 0x0
	public const char TABLE_START_SYMBOL = '\u5B'; //Field offset: 0x0
	public const char TABLE_END_SYMBOL = '\u5D'; //Field offset: 0x0
	public const char SUBKEY_SEPARATOR = '\u2E'; //Field offset: 0x0
	public const char NEWLINE_CHARACTER = '\uA'; //Field offset: 0x0
	public const char NEWLINE_CARRIAGE_RETURN_CHARACTER = '\uD'; //Field offset: 0x0
	public const char KEY_VALUE_SEPARATOR = '\u3D'; //Field offset: 0x0
	public const char ESCAPE_SYMBOL = '\u5C'; //Field offset: 0x0
	public const char COMMENT_SYMBOL = '\u23'; //Field offset: 0x0
	public const char BASIC_STRING_SYMBOL = '\u22'; //Field offset: 0x0
	public const char ARRAY_START_SYMBOL = '\u5B'; //Field offset: 0x0
	public const char ITEM_SEPARATOR = '\u2C'; //Field offset: 0x0
	public const char ARRAY_END_SYMBOL = '\u5D'; //Field offset: 0x0
	public const char INT_NUMBER_SEPARATOR = '\u5F'; //Field offset: 0x0
	public const char LITERAL_STRING_SYMBOL = '\u27'; //Field offset: 0x0
	public static readonly Regex IntegerPattern; //Field offset: 0x0
	public const string NEG_INF_VALUE = "-inf"; //Field offset: 0x0
	public const string POS_INF_VALUE = "+inf"; //Field offset: 0x0
	public const string INF_VALUE = "inf"; //Field offset: 0x0
	public const string NEG_NAN_VALUE = "-nan"; //Field offset: 0x0
	public const string POS_NAN_VALUE = "+nan"; //Field offset: 0x0
	public const string NAN_VALUE = "nan"; //Field offset: 0x0
	public const string FALSE_VALUE = "false"; //Field offset: 0x0
	public const char INLINE_TABLE_END_SYMBOL = '\u7D'; //Field offset: 0x0
	public static readonly Regex BasedIntegerPattern; //Field offset: 0x8
	public static readonly Regex FloatPattern; //Field offset: 0x10
	public static readonly Dictionary<String, Int32> IntegerBases; //Field offset: 0x18
	public static readonly Dictionary<Int32, String> BaseIdentifiers; //Field offset: 0x20
	public static readonly String[] RFC3339Formats; //Field offset: 0x28
	public static readonly String[] RFC3339LocalDateTimeFormats; //Field offset: 0x30
	public static readonly string LocalDateFormat; //Field offset: 0x38
	public static readonly String[] RFC3339LocalTimeFormats; //Field offset: 0x40
	public static readonly Char[] NewLineCharacters; //Field offset: 0x48

	private static TomlSyntax() { }

	public static bool IsBareKey(char c) { }

	public static bool IsBoolean(string s) { }

	public static bool IsEmptySpace(char c) { }

	public static bool IsFloat(string s) { }

	public static bool IsInteger(string s) { }

	public static bool IsIntegerWithBase(string s, out int numberBase) { }

	public static bool IsLineBreak(char c) { }

	public static bool IsNaN(string s) { }

	public static bool IsNegInf(string s) { }

	public static bool IsNewLine(char c) { }

	public static bool IsPosInf(string s) { }

	public static bool IsQuoted(char c) { }

	public static bool IsValueSeparator(char c) { }

	public static bool IsWhiteSpace(char c) { }

	public static bool ShouldBeEscaped(char c) { }

}

