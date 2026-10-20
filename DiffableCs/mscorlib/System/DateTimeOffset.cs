namespace System;

[IsReadOnly]
public struct DateTimeOffset : IComparable, IFormattable, IComparable<DateTimeOffset>, IEquatable<DateTimeOffset>, ISerializable, IDeserializationCallback, ISpanFormattable
{
	public static readonly DateTimeOffset MinValue; //Field offset: 0x0
	public static readonly DateTimeOffset MaxValue; //Field offset: 0x10
	public static readonly DateTimeOffset UnixEpoch; //Field offset: 0x20
	private readonly DateTime _dateTime; //Field offset: 0x0
	private readonly short _offsetMinutes; //Field offset: 0x8

	private DateTime ClockDateTime
	{
		private get { } //Length: 309
	}

	public DateTime DateTime
	{
		 get { } //Length: 78
	}

	public int Day
	{
		 get { } //Length: 193
	}

	public int Hour
	{
		 get { } //Length: 246
	}

	public DateTime LocalDateTime
	{
		 get { } //Length: 253
	}

	public int Millisecond
	{
		 get { } //Length: 247
	}

	public int Minute
	{
		 get { } //Length: 247
	}

	public int Month
	{
		 get { } //Length: 193
	}

	public static DateTimeOffset Now
	{
		 get { } //Length: 99
	}

	public TimeSpan Offset
	{
		 get { } //Length: 84
	}

	public int Second
	{
		 get { } //Length: 247
	}

	public long Ticks
	{
		 get { } //Length: 187
	}

	public TimeSpan TimeOfDay
	{
		 get { } //Length: 205
	}

	public DateTime UtcDateTime
	{
		 get { } //Length: 86
	}

	public static DateTimeOffset UtcNow
	{
		 get { } //Length: 99
	}

	public int Year
	{
		 get { } //Length: 191
	}

	private static DateTimeOffset() { }

	private DateTimeOffset(SerializationInfo info, StreamingContext context) { }

	public DateTimeOffset(int year, int month, int day, int hour, int minute, int second, int millisecond, Calendar calendar, TimeSpan offset) { }

	public DateTimeOffset(int year, int month, int day, int hour, int minute, int second, int millisecond, TimeSpan offset) { }

	public DateTimeOffset(long ticks, TimeSpan offset) { }

	public DateTimeOffset(DateTime dateTime, TimeSpan offset) { }

	public DateTimeOffset(int year, int month, int day, int hour, int minute, int second, TimeSpan offset) { }

	public DateTimeOffset(DateTime dateTime) { }

	public static int Compare(DateTimeOffset first, DateTimeOffset second) { }

	public override int CompareTo(DateTimeOffset other) { }

	public override bool Equals(DateTimeOffset other) { }

	public virtual bool Equals(object obj) { }

	public static DateTimeOffset FromFileTime(long fileTime) { }

	public static DateTimeOffset FromUnixTimeMilliseconds(long milliseconds) { }

	public static DateTimeOffset FromUnixTimeSeconds(long seconds) { }

	private DateTime get_ClockDateTime() { }

	public DateTime get_DateTime() { }

	public int get_Day() { }

	public int get_Hour() { }

	public DateTime get_LocalDateTime() { }

	public int get_Millisecond() { }

	public int get_Minute() { }

	public int get_Month() { }

	public static DateTimeOffset get_Now() { }

	public TimeSpan get_Offset() { }

	public int get_Second() { }

	public long get_Ticks() { }

	public TimeSpan get_TimeOfDay() { }

	public DateTime get_UtcDateTime() { }

	public static DateTimeOffset get_UtcNow() { }

	public int get_Year() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(DateTimeOffset left, DateTimeOffset right) { }

	public static DateTimeOffset op_Implicit(DateTime dateTime) { }

	public static bool op_Inequality(DateTimeOffset left, DateTimeOffset right) { }

	public static TimeSpan op_Subtraction(DateTimeOffset left, DateTimeOffset right) { }

	public static DateTimeOffset Parse(string input) { }

	public static DateTimeOffset Parse(string input, IFormatProvider formatProvider) { }

	public static DateTimeOffset Parse(string input, IFormatProvider formatProvider, DateTimeStyles styles) { }

	public static DateTimeOffset ParseExact(string input, String[] formats, IFormatProvider formatProvider, DateTimeStyles styles) { }

	public static DateTimeOffset ParseExact(string input, string format, IFormatProvider formatProvider, DateTimeStyles styles) { }

	private override int System.IComparable.CompareTo(object obj) { }

	private override void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	public DateTimeOffset ToLocalTime() { }

	internal DateTimeOffset ToLocalTime(bool throwOnOverflow) { }

	public virtual string ToString() { }

	public string ToString(IFormatProvider formatProvider) { }

	public override string ToString(string format, IFormatProvider formatProvider) { }

	public string ToString(string format) { }

	public DateTimeOffset ToUniversalTime() { }

	public long ToUnixTimeMilliseconds() { }

	public long ToUnixTimeSeconds() { }

	public override bool TryFormat(Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider formatProvider = null) { }

	public static bool TryParse(string input, out DateTimeOffset result) { }

	public static bool TryParse(string input, IFormatProvider formatProvider, DateTimeStyles styles, out DateTimeOffset result) { }

	public static bool TryParseExact(string input, string format, IFormatProvider formatProvider, DateTimeStyles styles, out DateTimeOffset result) { }

	private static DateTime ValidateDate(DateTime dateTime, TimeSpan offset) { }

	private static short ValidateOffset(TimeSpan offset) { }

	private static DateTimeStyles ValidateStyles(DateTimeStyles style, string parameterName) { }

}

