namespace Uncapped;

[Extension]
public static class DateTimeUtilities
{
	private const string PacificTimeZone = "Pacific Standard Time"; //Field offset: 0x0
	public const string DefaultTimeZoneCode = "Pacific Standard Time"; //Field offset: 0x0
	public static readonly TimeZoneInfo DefaultTimeZone; //Field offset: 0x0
	private static readonly DateTime EPOCH_DATE_TIME; //Field offset: 0x8
	private static readonly ulong MaxSeconds; //Field offset: 0x10
	private static TimeSpan OneDayTimeSpan; //Field offset: 0x18

	private static DateTimeUtilities() { }

	public static DateTime ConvertServerUnixTimeToDateTime(ulong unixTimeStartSeconds) { }

	[Extension]
	public static ulong FromLocalToServerStorageData(DateTime dateTime) { }

	[Extension]
	public static string GetCurentTimeZoneName(DateTime dateTime) { }

	public static bool IsServerTimeValid(ulong value) { }

	public static DateTime StartOfDay(DateTime value, TimeZoneInfo targetTimeZone = null) { }

	public static TimeSpan TimeTillNextRefresh(DateTime nextRefreshTime) { }

}

