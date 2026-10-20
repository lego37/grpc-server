namespace Uncapped;

[Extension]
public static class LocalizationUtilities
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Locale <.cctor>b__0_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public string languageCode; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal bool <TryGetLocaleForSteamLanguageCode>b__0(SteamLanguageCodeToLocaleIdMapping code) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public LocaleIdentifier localeId; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal bool <TryGetSteamLanguageCodeForLocaleId>b__0(SteamLanguageCodeToLocaleIdMapping code) { }

	}

	private class SteamLanguageCodeToLocaleIdMapping
	{
		[CompilerGenerated]
		private string <SteamLanguageCode>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private LocaleIdentifier <LocaleId>k__BackingField; //Field offset: 0x18

		public LocaleIdentifier LocaleId
		{
			[CompilerGenerated]
			 get { } //Length: 11
			[CompilerGenerated]
			 set { } //Length: 82
		}

		public string SteamLanguageCode
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 82
		}

		public SteamLanguageCodeToLocaleIdMapping(string steamLanguageCode, LocaleIdentifier localeId) { }

		[CompilerGenerated]
		public LocaleIdentifier get_LocaleId() { }

		[CompilerGenerated]
		public string get_SteamLanguageCode() { }

		[CompilerGenerated]
		public void set_LocaleId(LocaleIdentifier value) { }

		[CompilerGenerated]
		public void set_SteamLanguageCode(string value) { }

	}

	private static readonly Lazy<Locale> EnglishStorage; //Field offset: 0x0
	public const string EnglishLocaleId = "en-US"; //Field offset: 0x0
	private static readonly List<SteamLanguageCodeToLocaleIdMapping> LocaleIdentifierMapping; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly String[] <ActiveLocales>k__BackingField; //Field offset: 0x10

	public static String[] ActiveLocales
	{
		[CompilerGenerated]
		 get { } //Length: 84
	}

	public static Locale EnglishLocale
	{
		 get { } //Length: 121
	}

	private static LocalizationUtilities() { }

	[Extension]
	private static void Add(List<SteamLanguageCodeToLocaleIdMapping> list, string steamCode, LocaleIdentifier localeId) { }

	[CompilerGenerated]
	public static String[] get_ActiveLocales() { }

	public static Locale get_EnglishLocale() { }

	public static bool TryGetLocaleForSteamLanguageCode(string languageCode, out LocaleIdentifier locale) { }

	public static bool TryGetLocalizedStringValue(TableReference table, long id, out string localizedValue) { }

	public static bool TryGetLocalizedStringValue(TableReference table, TableEntryReference entry, Locale locale, out string localizedValue) { }

	public static bool TryGetLocalizedStringValueEn(TableReference table, TableEntryReference entry, out string localizedValue) { }

	public static bool TryGetSteamLanguageCodeForLocaleId(LocaleIdentifier localeId, out string steamLanguageCode) { }

}

