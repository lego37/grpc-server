namespace Doozy.Runtime.Common;

public static class Debugger
{
	internal enum LogType
	{
		Assert = 0,
		Error = 1,
		Warning = 2,
		Log = 3,
		Exception = 4,
	}

	private static ILogger s_logger; //Field offset: 0x0
	private const string ERROR_COLOR_CODE = "#D9534F"; //Field offset: 0x0
	private const string INFO_COLOR_CODE = "#1C7CD5"; //Field offset: 0x0
	private const string OK_COLOR_CODE = "#5CB85C"; //Field offset: 0x0
	private const string WARNING_COLOR_CODE = "#EE9800"; //Field offset: 0x0

	private static ILogger logger
	{
		private get { } //Length: 217
	}

	private static ILogger loggingSolution
	{
		private get { } //Length: 53
	}

	private static string DoozyPrefix(LogType logType) { }

	private static ILogger get_logger() { }

	private static ILogger get_loggingSolution() { }

	public static void Log(object message, object context = null) { }

	public static void LogError(object message, object context = null) { }

	public static void LogWarning(object message, object context = null) { }

}

