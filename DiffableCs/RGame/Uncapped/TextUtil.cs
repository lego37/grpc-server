namespace Uncapped;

public static class TextUtil
{

	private static string DefaultNoKeyString
	{
		private get { } //Length: 117
	}

	public static string HotKeyNotFound
	{
		 get { } //Length: 117
	}

	private static KeyboardTranslationTable KeyboardTranslationTable
	{
		private get { } //Length: 91
	}

	private static string ToolTipNoKeyString
	{
		private get { } //Length: 117
	}

	private static string get_DefaultNoKeyString() { }

	public static string get_HotKeyNotFound() { }

	private static KeyboardTranslationTable get_KeyboardTranslationTable() { }

	private static string get_ToolTipNoKeyString() { }

	public static string GetDeckSlotLocalizationKey(DeckSlotFlags deckSlot) { }

	public static string GetKeyDisplayName(string controlPath) { }

	private static string GetKeyDisplayNameWithFallback(string controlPath, string unmappedFallbackValue) { }

	public static string GetKeyToolTipDisplayName(string controlPath) { }

	public static void InitializeCultureNumberFormat() { }

	public static string TagStringWithColor(string text, Color color) { }

	public static string TagStringWithColor(string text, string colorHexString) { }

}

