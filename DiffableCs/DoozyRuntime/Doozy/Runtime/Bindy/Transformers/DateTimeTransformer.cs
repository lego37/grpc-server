namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "DateTime", menuName = "Doozy/Bindy/Transformer/DateTime", order = -950)]
public class DateTimeTransformer : ValueTransformer
{
	internal enum CultureType
	{
		Current = 0,
		Invariant = 1,
		Specific = 2,
	}

	internal enum DateTimeFormatType
	{
		Custom = 0,
		ShortDate = 1,
		LongDate = 2,
		FullDateTime = 3,
		GeneralDate = 4,
		LongTime = 5,
		ShortTime = 6,
		MonthDayYear = 7,
		MonthYear = 8,
		MonthDay = 9,
		DayMonthYear = 10,
		YearMonthDay = 11,
		WeekdayMonthDayYear = 12,
		WeekdayMonthDay = 13,
		WeekdayAbbrMonthDayYear = 14,
		WeekdayAbbrMonthDay = 15,
		HourMinute24 = 16,
		HourMinuteSecond24 = 17,
		HourMinute12 = 18,
		HourMinuteSecond12 = 19,
	}

	[SerializeField]
	private DateTimeFormatType FormatType; //Field offset: 0x20
	[SerializeField]
	private string CustomDateTimeFormat; //Field offset: 0x28
	[SerializeField]
	private CultureType Culture; //Field offset: 0x30
	[SerializeField]
	private string CultureName; //Field offset: 0x38

	public CultureType culture
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public string cultureName
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public string customDateTimeFormat
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public virtual string description
	{
		 get { } //Length: 49
	}

	public DateTimeFormatType formatType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 468
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public DateTimeTransformer() { }

	public CultureType get_culture() { }

	public string get_cultureName() { }

	public string get_customDateTimeFormat() { }

	public virtual string get_description() { }

	public DateTimeFormatType get_formatType() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	private CultureInfo GetCultureInfoFromType(CultureType cultureType) { }

	private static string GetFormatString(DateTimeFormatType formatType) { }

	public void set_culture(CultureType value) { }

	public void set_cultureName(string value) { }

	public void set_customDateTimeFormat(string value) { }

	public void set_formatType(DateTimeFormatType value) { }

	public virtual object Transform(object source, object target) { }

}

