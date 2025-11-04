namespace Doozy.Runtime.Bindy.Transformers;

public static class CountryCode
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public string cleanedNumber; //Field offset: 0x10
		public Func<String, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <GetCountryCode>b__0(string key) { }

	}

	private static readonly Dictionary<String, String> Codes; //Field offset: 0x0

	private static CountryCode() { }

	public static string GetCountryCode(string phoneNumber) { }

	public static bool IsValid(string phoneNumber) { }

}

