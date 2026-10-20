namespace Doozy.Runtime.Bindy.Transformers;

public class PhoneNumberPattern
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Char, Boolean> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <GetPatternDigitCount>b__7_0(char c) { }

	}

	internal class Patterns
	{

		public static PhoneNumberPattern argentina
		{
			 get { } //Length: 353
		}

		public static PhoneNumberPattern australia
		{
			 get { } //Length: 353
		}

		public static PhoneNumberPattern brazil
		{
			 get { } //Length: 353
		}

		public static PhoneNumberPattern canada
		{
			 get { } //Length: 316
		}

		public static PhoneNumberPattern china
		{
			 get { } //Length: 316
		}

		public static PhoneNumberPattern defaultPattern
		{
			 get { } //Length: 316
		}

		public static PhoneNumberPattern france
		{
			 get { } //Length: 353
		}

		public static PhoneNumberPattern germany
		{
			 get { } //Length: 353
		}

		public static PhoneNumberPattern india
		{
			 get { } //Length: 316
		}

		public static PhoneNumberPattern international
		{
			 get { } //Length: 316
		}

		public static PhoneNumberPattern italy
		{
			 get { } //Length: 353
		}

		public static PhoneNumberPattern japan
		{
			 get { } //Length: 353
		}

		public static PhoneNumberPattern mexico
		{
			 get { } //Length: 353
		}

		public static PhoneNumberPattern puertoRico
		{
			 get { } //Length: 316
		}

		public static PhoneNumberPattern russia
		{
			 get { } //Length: 316
		}

		public static PhoneNumberPattern southKorea
		{
			 get { } //Length: 353
		}

		public static PhoneNumberPattern spain
		{
			 get { } //Length: 353
		}

		public static PhoneNumberPattern sweden
		{
			 get { } //Length: 353
		}

		public static PhoneNumberPattern unitedKingdom
		{
			 get { } //Length: 353
		}

		public static PhoneNumberPattern unitedStatesPattern
		{
			 get { } //Length: 316
		}

		public Patterns() { }

		public static PhoneNumberPattern get_argentina() { }

		public static PhoneNumberPattern get_australia() { }

		public static PhoneNumberPattern get_brazil() { }

		public static PhoneNumberPattern get_canada() { }

		public static PhoneNumberPattern get_china() { }

		public static PhoneNumberPattern get_defaultPattern() { }

		public static PhoneNumberPattern get_france() { }

		public static PhoneNumberPattern get_germany() { }

		public static PhoneNumberPattern get_india() { }

		public static PhoneNumberPattern get_international() { }

		public static PhoneNumberPattern get_italy() { }

		public static PhoneNumberPattern get_japan() { }

		public static PhoneNumberPattern get_mexico() { }

		public static PhoneNumberPattern get_puertoRico() { }

		public static PhoneNumberPattern get_russia() { }

		public static PhoneNumberPattern get_southKorea() { }

		public static PhoneNumberPattern get_spain() { }

		public static PhoneNumberPattern get_sweden() { }

		public static PhoneNumberPattern get_unitedKingdom() { }

		public static PhoneNumberPattern get_unitedStatesPattern() { }

	}

	public string Local; //Field offset: 0x10
	public string International; //Field offset: 0x18

	public PhoneNumberPattern() { }

	public PhoneNumberPattern(string localPattern = "", string internationalPattern = "") { }

	private int GetPatternDigitCount(string phoneNumber) { }

	private bool IsInternational(string phoneNumber) { }

	public string ParsePhoneNumber(string phoneNumber) { }

	public ValueTuple<String, String> Process(bool isInternational) { }

	public virtual string ToString() { }

}

