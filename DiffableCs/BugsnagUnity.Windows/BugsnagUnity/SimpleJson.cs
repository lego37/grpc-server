namespace BugsnagUnity;

[GeneratedCode("simple-json", "1.0.0")]
internal static class SimpleJson
{
	private const int TOKEN_NONE = 0; //Field offset: 0x0
	private static readonly Char[] EscapeTable; //Field offset: 0x0
	private const int BUILDER_CAPACITY = 2000; //Field offset: 0x0
	private const int TOKEN_NULL = 11; //Field offset: 0x0
	private const int TOKEN_FALSE = 10; //Field offset: 0x0
	private const int TOKEN_TRUE = 9; //Field offset: 0x0
	private const int TOKEN_STRING = 7; //Field offset: 0x0
	private const int TOKEN_NUMBER = 8; //Field offset: 0x0
	private const int TOKEN_COLON = 5; //Field offset: 0x0
	private const int TOKEN_SQUARED_CLOSE = 4; //Field offset: 0x0
	private const int TOKEN_SQUARED_OPEN = 3; //Field offset: 0x0
	private const int TOKEN_CURLY_CLOSE = 2; //Field offset: 0x0
	private const int TOKEN_CURLY_OPEN = 1; //Field offset: 0x0
	private const int TOKEN_COMMA = 6; //Field offset: 0x0
	private static readonly Char[] EscapeCharacters; //Field offset: 0x8
	private static readonly string EscapeCharactersString; //Field offset: 0x10
	private static IJsonSerializerStrategy _currentJsonSerializerStrategy; //Field offset: 0x18
	private static PocoJsonSerializerStrategy _pocoJsonSerializerStrategy; //Field offset: 0x20

	public static IJsonSerializerStrategy CurrentJsonSerializerStrategy
	{
		 get { } //Length: 507
		 set { } //Length: 183
	}

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static PocoJsonSerializerStrategy PocoJsonSerializerStrategy
	{
		 get { } //Length: 270
	}

	private static SimpleJson() { }

	private static string ConvertFromUtf32(int utf32) { }

	public static object DeserializeObject(string json) { }

	public static object DeserializeObject(string json, Type type, IJsonSerializerStrategy jsonSerializerStrategy) { }

	public static object DeserializeObject(string json, Type type) { }

	public static T DeserializeObject(string json, IJsonSerializerStrategy jsonSerializerStrategy) { }

	public static T DeserializeObject(string json) { }

	private static void EatWhitespace(Char[] json, ref int index) { }

	public static string EscapeToJavascriptString(string jsonString) { }

	public static IJsonSerializerStrategy get_CurrentJsonSerializerStrategy() { }

	public static PocoJsonSerializerStrategy get_PocoJsonSerializerStrategy() { }

	private static int GetLastIndexOfNumber(Char[] json, int index) { }

	private static void IntToHex(int value, Char[] hex) { }

	private static int LookAhead(Char[] json, int index) { }

	private static int NextToken(Char[] json, ref int index) { }

	private static JsonArray ParseArray(Char[] json, ref int index, ref bool success) { }

	private static object ParseNumber(Char[] json, ref int index, ref bool success) { }

	private static IDictionary<String, Object> ParseObject(Char[] json, ref int index, ref bool success) { }

	private static string ParseString(Char[] json, ref int index, ref bool success) { }

	private static object ParseValue(Char[] json, ref int index, ref bool success) { }

	private static bool SerializeArray(IJsonSerializerStrategy jsonSerializerStrategy, IEnumerable anArray, StreamWriter writer, IDictionary seen, IDictionary filters, bool applyFilters) { }

	private static bool SerializeNumber(object number, StreamWriter writer) { }

	public static void SerializeObject(object json, StreamWriter writer, IJsonSerializerStrategy jsonSerializerStrategy, IDictionary seen) { }

	public static void SerializeObject(object json, StreamWriter writer, IDictionary filters) { }

	private static bool SerializeObject(IJsonSerializerStrategy jsonSerializerStrategy, IEnumerable keys, IEnumerable values, StreamWriter writer, IDictionary seen, IDictionary filters, bool applyFilters) { }

	public static void SerializeObject(object json, StreamWriter writer, IJsonSerializerStrategy jsonSerializerStrategy, IDictionary seen, IDictionary filters) { }

	public static void SerializeObject(object json, StreamWriter writer) { }

	private static bool SerializeString(string aString, StreamWriter writer) { }

	private static bool SerializeValue(IJsonSerializerStrategy jsonSerializerStrategy, object value, StreamWriter writer, IDictionary seen, IDictionary filters, bool applyFilters) { }

	public static void set_CurrentJsonSerializerStrategy(IJsonSerializerStrategy value) { }

	public static bool TryDeserializeObject(string json, out object obj) { }

}

