namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "DateTime To Time Ago", menuName = "Doozy/Bindy/Transformer/DateTime to Time Ago", order = -950)]
public class DateTimeToTimeAgoTransformer : ValueTransformer
{
	[SerializeField]
	private string JustNowText; //Field offset: 0x20
	[SerializeField]
	private string PastTextFormat; //Field offset: 0x28
	[SerializeField]
	private string FutureTextFormat; //Field offset: 0x30
	[SerializeField]
	private string SecondTextSingular; //Field offset: 0x38
	[SerializeField]
	private string SecondTextPlural; //Field offset: 0x40
	[SerializeField]
	private string MinuteTextSingular; //Field offset: 0x48
	[SerializeField]
	private string MinuteTextPlural; //Field offset: 0x50
	[SerializeField]
	private string HourTextSingular; //Field offset: 0x58
	[SerializeField]
	private string HourTextPlural; //Field offset: 0x60
	[SerializeField]
	private string DayTextSingular; //Field offset: 0x68
	[SerializeField]
	private string DayTextPlural; //Field offset: 0x70
	[SerializeField]
	private string WeekTextSingular; //Field offset: 0x78
	[SerializeField]
	private string WeekTextPlural; //Field offset: 0x80
	[SerializeField]
	private string MonthTextSingular; //Field offset: 0x88
	[SerializeField]
	private string MonthTextPlural; //Field offset: 0x90
	[SerializeField]
	private string YearTextSingular; //Field offset: 0x98
	[SerializeField]
	private string YearTextPlural; //Field offset: 0xA0
	[SerializeField]
	private string YesterdayText; //Field offset: 0xA8
	[SerializeField]
	private string TomorrowText; //Field offset: 0xB0
	[SerializeField]
	private string LastWeekText; //Field offset: 0xB8
	[SerializeField]
	private string NextWeekText; //Field offset: 0xC0
	[SerializeField]
	private string LastMonthText; //Field offset: 0xC8
	[SerializeField]
	private string NextMonthText; //Field offset: 0xD0
	[SerializeField]
	private string LastYearText; //Field offset: 0xD8
	[SerializeField]
	private string NextYearText; //Field offset: 0xE0

	public string dayTextPlural
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public string dayTextSingular
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public virtual string description
	{
		 get { } //Length: 49
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 284
	}

	public string futureTextFormat
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public string hourTextPlural
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public string hourTextSingular
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public string justNowText
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public string lastMonthText
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public string lastWeekText
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public string lastYearText
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public string minuteTextPlural
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public string minuteTextSingular
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public string monthTextPlural
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public string monthTextSingular
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public string nextMonthText
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public string nextWeekText
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public string nextYearText
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public string pastTextFormat
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public string secondTextPlural
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public string secondTextSingular
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public string tomorrowText
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public string weekTextPlural
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public string weekTextSingular
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public string yearTextPlural
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public string yearTextSingular
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public string yesterdayText
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public DateTimeToTimeAgoTransformer() { }

	public string get_dayTextPlural() { }

	public string get_dayTextSingular() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	public string get_futureTextFormat() { }

	public string get_hourTextPlural() { }

	public string get_hourTextSingular() { }

	public string get_justNowText() { }

	public string get_lastMonthText() { }

	public string get_lastWeekText() { }

	public string get_lastYearText() { }

	public string get_minuteTextPlural() { }

	public string get_minuteTextSingular() { }

	public string get_monthTextPlural() { }

	public string get_monthTextSingular() { }

	public string get_nextMonthText() { }

	public string get_nextWeekText() { }

	public string get_nextYearText() { }

	public string get_pastTextFormat() { }

	public string get_secondTextPlural() { }

	public string get_secondTextSingular() { }

	public string get_tomorrowText() { }

	protected virtual Type[] get_toTypes() { }

	public string get_weekTextPlural() { }

	public string get_weekTextSingular() { }

	public string get_yearTextPlural() { }

	public string get_yearTextSingular() { }

	public string get_yesterdayText() { }

	public void set_dayTextPlural(string value) { }

	public void set_dayTextSingular(string value) { }

	public void set_futureTextFormat(string value) { }

	public void set_hourTextPlural(string value) { }

	public void set_hourTextSingular(string value) { }

	public void set_justNowText(string value) { }

	public void set_lastMonthText(string value) { }

	public void set_lastWeekText(string value) { }

	public void set_lastYearText(string value) { }

	public void set_minuteTextPlural(string value) { }

	public void set_minuteTextSingular(string value) { }

	public void set_monthTextPlural(string value) { }

	public void set_monthTextSingular(string value) { }

	public void set_nextMonthText(string value) { }

	public void set_nextWeekText(string value) { }

	public void set_nextYearText(string value) { }

	public void set_pastTextFormat(string value) { }

	public void set_secondTextPlural(string value) { }

	public void set_secondTextSingular(string value) { }

	public void set_tomorrowText(string value) { }

	public void set_weekTextPlural(string value) { }

	public void set_weekTextSingular(string value) { }

	public void set_yearTextPlural(string value) { }

	public void set_yearTextSingular(string value) { }

	public void set_yesterdayText(string value) { }

	public virtual object Transform(object source, object target) { }

}

